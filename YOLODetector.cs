using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CameraApplication
{
    public class YOLODetector : IDisposable
    {
        private InferenceSession _inferenceSession;
        private readonly int _inputWidth = 640;
        private readonly int _inputHeight = 640;

        private class TrackedPerson
        {
            public int Id { get; set; }
            public Rect LastBBox { get; set; }
            public string LastState { get; set; } = "";
            public DateTime LastActiveTime { get; set; } = DateTime.Now;
            public PointF LastCenter => new PointF(LastBBox.X + LastBBox.Width / 2f, LastBBox.Y + LastBBox.Height / 2f);
        }

        private List<TrackedPerson> _trackedPersons = new();
        private int _nextPersonId = 1;

        private const float MATCH_DISTANCE_THRESHOLD = 80f;
        private const float MOVEMENT_THRESHOLD = 15f;

        public YOLODetector(string modelPath)
        {
            var opts = new SessionOptions { GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL };
            _inferenceSession = new InferenceSession(modelPath, opts);
        }

        public List<Detection> Detect(Mat frame, float confThreshold = 0.4f, List<PoseDetector.PoseResult> poses = null)
        {
            var inputTensor = PreprocessImage(frame);
            var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor("images", inputTensor) };
            using var results = _inferenceSession.Run(inputs);
            var output = results.First().AsEnumerable<float>().ToArray();
            var detections = ParseOutput(output, frame.Width, frame.Height, confThreshold);

            if (poses != null && poses.Count > 0)
                MatchPosesToDetections(detections, poses);

            UpdateTracking(detections);
            return detections;
        }

        private void MatchPosesToDetections(List<Detection> detections, List<PoseDetector.PoseResult> poses)
        {
            foreach (var det in detections.Where(d => d.ClassId == 0))
            {
                PoseDetector.PoseResult best = null;
                float bestIoU = 0.3f;
                foreach (var pose in poses)
                {
                    float iou = IoU(det.BBox, pose.BBox);
                    if (iou > bestIoU) { bestIoU = iou; best = pose; }
                }
                if (best != null)
                {
                    det.PersonState = best.GetState();
                    det.PoseResult = best;
                }
                else
                {
                    det.PersonState = FallbackState(det.BBox);
                }
            }
        }

        private static string FallbackState(Rect bbox)
        {
            float ratio = (float)bbox.Height / Math.Max(bbox.Width, 1);
            if (ratio < 1.1f) return "O'tirgan";
            if (ratio > 1.6f) return "Tik";
            return "Yurib";
        }

        private void UpdateTracking(List<Detection> detections)
        {
            var personDets = detections.Where(d => d.ClassId == 0).ToList();
            var matchedIds = new HashSet<int>();

            foreach (var det in personDets)
            {
                var center = new PointF(det.BBox.X + det.BBox.Width / 2f, det.BBox.Y + det.BBox.Height / 2f);
                TrackedPerson best = null;
                float bestDist = MATCH_DISTANCE_THRESHOLD;

                foreach (var tp in _trackedPersons)
                {
                    if (matchedIds.Contains(tp.Id)) continue;
                    float d = Dist(center, tp.LastCenter);
                    if (d < bestDist) { bestDist = d; best = tp; }
                }

                if (best != null)
                {
                    float movement = Dist(center, best.LastCenter);
                    string newState = det.PersonState;
                    bool moving = movement > MOVEMENT_THRESHOLD;
                    bool stChanged = newState != best.LastState && (newState == "Tik" || newState == "Yurib");

                    if (moving || stChanged)
                        best.LastActiveTime = DateTime.Now;

                    best.LastBBox = det.BBox;
                    best.LastState = newState;
                    matchedIds.Add(best.Id);
                    det.TrackId = best.Id;
                }
                else
                {
                    var np = new TrackedPerson
                    {
                        Id = _nextPersonId++,
                        LastBBox = det.BBox,
                        LastState = det.PersonState,
                        LastActiveTime = DateTime.Now
                    };
                    _trackedPersons.Add(np);
                    matchedIds.Add(np.Id);
                    det.TrackId = np.Id;
                }
            }

            _trackedPersons.RemoveAll(tp => !matchedIds.Contains(tp.Id) &&
                (DateTime.Now - tp.LastActiveTime).TotalSeconds > 5);
        }

        private static float Dist(PointF a, PointF b)
        {
            float dx = a.X - b.X, dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public static List<List<Detection>> GroupIntoRows(List<Detection> personDetections, float rowTolerance = 0.15f)
        {
            if (!personDetections.Any()) return new();
            var sorted = personDetections.OrderBy(d => d.BBox.Y + d.BBox.Height / 2f).ToList();
            var rows = new List<List<Detection>>();
            var currentRow = new List<Detection> { sorted[0] };
            for (int i = 1; i < sorted.Count; i++)
            {
                float prevY = sorted[i - 1].BBox.Y + sorted[i - 1].BBox.Height / 2f;
                float currY = sorted[i].BBox.Y + sorted[i].BBox.Height / 2f;
                float avgH = (sorted[i - 1].BBox.Height + sorted[i].BBox.Height) / 2f;
                float thr = avgH * rowTolerance + 30f;
                if (Math.Abs(currY - prevY) <= thr)
                    currentRow.Add(sorted[i]);
                else
                {
                    rows.Add(currentRow);
                    currentRow = new List<Detection> { sorted[i] };
                }
            }
            rows.Add(currentRow);
            return rows;
        }

        private DenseTensor<float> PreprocessImage(Mat frame)
        {
            using var resized = new Mat();
            Cv2.Resize(frame, resized, new OpenCvSharp.Size(_inputWidth, _inputHeight));
            var tensor = new DenseTensor<float>(new[] { 1, 3, _inputHeight, _inputWidth });
            for (int y = 0; y < _inputHeight; y++)
                for (int x = 0; x < _inputWidth; x++)
                {
                    var p = resized.At<Vec3b>(y, x);
                    tensor[0, 0, y, x] = p.Item2 / 255f;
                    tensor[0, 1, y, x] = p.Item1 / 255f;
                    tensor[0, 2, y, x] = p.Item0 / 255f;
                }
            return tensor;
        }

        private List<Detection> ParseOutput(float[] output, int imgW, int imgH, float conf)
        {
            var dets = new List<Detection>();
            int nd = 8400, nc = 80;
            for (int i = 0; i < nd; i++)
            {
                float x = output[i], y = output[i + nd], w = output[i + nd * 2], h = output[i + nd * 3];
                float maxScore = 0; int cls = 0;
                for (int c = 0; c < nc; c++)
                {
                    float s = output[i + nd * (4 + c)];
                    if (s > maxScore) { maxScore = s; cls = c; }
                }
                if (maxScore < conf) continue;

                float x1 = Math.Max(0, (x - w / 2) * imgW / _inputWidth);
                float y1 = Math.Max(0, (y - h / 2) * imgH / _inputHeight);
                float x2 = Math.Min(imgW, (x + w / 2) * imgW / _inputWidth);
                float y2 = Math.Min(imgH, (y + h / 2) * imgH / _inputHeight);
                if (x2 <= x1 || y2 <= y1) continue;

                dets.Add(new Detection
                {
                    ClassId = cls,
                    Confidence = maxScore,
                    BBox = new Rect((int)x1, (int)y1, (int)(x2 - x1), (int)(y2 - y1))
                });
            }
            return ApplyNMS(dets);
        }

        private List<Detection> ApplyNMS(List<Detection> dets, float iouThr = 0.45f)
        {
            var result = new List<Detection>();
            var sorted = dets.OrderByDescending(d => d.Confidence).ToList();
            while (sorted.Count > 0)
            {
                var best = sorted[0]; result.Add(best); sorted.RemoveAt(0);
                sorted = sorted.Where(d => d.ClassId != best.ClassId || IoU(best.BBox, d.BBox) < iouThr).ToList();
            }
            return result;
        }

        private float IoU(Rect a, Rect b)
        {
            var ins = a.Intersect(b);
            if (ins.Width <= 0 || ins.Height <= 0) return 0;
            float ia = ins.Width * ins.Height;
            float ua = a.Width * a.Height + b.Width * b.Height - ia;
            return ua > 0 ? ia / ua : 0;
        }

        public void Dispose() => _inferenceSession?.Dispose();

        public class Detection
        {
            public int ClassId { get; set; }
            public float Confidence { get; set; }
            public Rect BBox { get; set; }
            public int TrackId { get; set; }
            public int RowIndex { get; set; } = -1;
            public string PersonState { get; set; } = "Yurib";
            public PoseDetector.PoseResult PoseResult { get; set; } = null;
            public string GetPersonState() => PersonState;
        }
    }
}