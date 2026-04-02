//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;
//using Guna.Charts.WinForms;

//namespace CameraApplication.AllForms
//{
//    public partial class CameraControl1 : UserControl
//    {
//        // ── Tarix ma'lumotlari (oxirgi 60 ta qiymat) ──
//        private const int MAX_POINTS = 60;

//        private Queue<int> _peopleHistory = new Queue<int>();
//        private Queue<int> _phoneHistory = new Queue<int>();
//        private Queue<int> _sittingHistory = new Queue<int>();
//        private Queue<int> _standingHistory = new Queue<int>();
//        private Queue<int> _walkingHistory = new Queue<int>();
//        private Queue<int> _rowHistory = new Queue<int>();

//        // ── Joriy qiymatlar ──
//        private int _people, _phones, _sitting, _standing, _walking, _rows;

//        // ── GunaLineDataset lar ──
//        private GunaLineDataset _dsPeople;
//        private GunaLineDataset _dsPhones;
//        private GunaLineDataset _dsSitting;
//        private GunaLineDataset _dsStanding;
//        private GunaLineDataset _dsWalking;
//        private GunaLineDataset _dsRows;

//        // ── BackRequested event (Form1 uchun) ──
//        public event EventHandler BackRequested;

//        public CameraControl1()
//        {
//            InitializeComponent();
//        }

//        private void CameraControl1_Load(object sender, EventArgs e)
//        {
//            InitializeChart();
//        }

//        /// <summary>
//        /// ══════════════════════════════════════════════
//        /// </summary>
//        // CHART SOZLASH
//        // ══════════════════════════════════════════════
//        //private void InitializeChart()
//        //{
//        //    gunaChart1.Datasets.Clear();

//        //    // ── Datasetlar yaratish ──
//        //    _dsPeople = CreateDataset("Odamlar", Color.DodgerBlue);
//        //    _dsPhones = CreateDataset("Telefonlar", Color.OrangeRed);
//        //    _dsSitting = CreateDataset("O'tirgan", Color.MediumPurple);
//        //    _dsStanding = CreateDataset("Tik", Color.LimeGreen);
//        //    _dsWalking = CreateDataset("Yurib", Color.Gold);
//        //    _dsRows = CreateDataset("Qatorlar", Color.Cyan);

//        //    // ── Datasetlarni chartga qo'shish ──
//        //    gunaChart1.Datasets.Add(_dsPeople);
//        //    gunaChart1.Datasets.Add(_dsPhones);
//        //    gunaChart1.Datasets.Add(_dsSitting);
//        //    gunaChart1.Datasets.Add(_dsStanding);
//        //    gunaChart1.Datasets.Add(_dsWalking);
//        //    gunaChart1.Datasets.Add(_dsRows);

//        //    // ── Boshlang'ich bo'sh ma'lumotlar ──
//        //    for (int i = 0; i < MAX_POINTS; i++)
//        //    {
//        //        string lbl = i.ToString();
//        //        //var ds = new GunaLineDataset();

//        //        _dsPeople.DataPoints.Add(lbl, 0);
//        //        _dsPhones.DataPoints.Add(lbl, 0);
//        //        _dsSitting.DataPoints.Add(lbl, 0);
//        //        _dsStanding.DataPoints.Add(lbl, 0);
//        //        _dsWalking.DataPoints.Add(lbl, 0);
//        //        _dsRows.DataPoints.Add(lbl, 0);

//        //        _peopleHistory.Enqueue(0);
//        //        _phoneHistory.Enqueue(0);
//        //        _sittingHistory.Enqueue(0);
//        //        _standingHistory.Enqueue(0);
//        //        _walkingHistory.Enqueue(0);
//        //        _rowHistory.Enqueue(0);
//        //    }

//        //    gunaChart1.Update();
//        //}

//        private void InitializeChart()
//        {
//            gunaChart1.Datasets.Clear();


//            gunaChart1.YAxes.Ticks.Minimum = 0;
//            gunaChart1.YAxes.Ticks.Maximum = 100;

//            // ── Datasetlar yaratish ──
//            _dsPeople = CreateDataset("Odamlar", Color.DodgerBlue);
//            _dsPhones = CreateDataset("Telefonlar", Color.OrangeRed);
//            _dsSitting = CreateDataset("O'tirgan", Color.MediumPurple);
//            _dsStanding = CreateDataset("Tik", Color.LimeGreen);
//            _dsWalking = CreateDataset("Yurib", Color.Gold);
//            _dsRows = CreateDataset("Qatorlar", Color.Cyan);

//            gunaChart1.Datasets.Add(_dsPeople);
//            gunaChart1.Datasets.Add(_dsPhones);
//            gunaChart1.Datasets.Add(_dsSitting);
//            gunaChart1.Datasets.Add(_dsStanding);
//            gunaChart1.Datasets.Add(_dsWalking);
//            gunaChart1.Datasets.Add(_dsRows);

//            // ══════════════════════════════════════════
//            // X O'QI: faqat muhim nuqtalarga label berish
//            // index 0="60s", 30="30s", 50="10s", 59="0s"
//            // ══════════════════════════════════════════
//            var xLabels = new string[MAX_POINTS];
//            for (int i = 0; i < MAX_POINTS; i++)
//                xLabels[i] = ""; // boshqalar bo'sh

//            xLabels[0] = "60s";
//            xLabels[30] = "30s";
//            xLabels[50] = "10s";
//            xLabels[59] = "0s";

//            // ── Boshlang'ich bo'sh ma'lumotlar ──
//            for (int i = 0; i < MAX_POINTS; i++)
//            {
//                string lbl = xLabels[i]; // X label shu yerda beriladi

//                _dsPeople.DataPoints.Add(lbl, 0);
//                _dsPhones.DataPoints.Add(lbl, 0);
//                _dsSitting.DataPoints.Add(lbl, 0);
//                _dsStanding.DataPoints.Add(lbl, 0);
//                _dsWalking.DataPoints.Add(lbl, 0);
//                _dsRows.DataPoints.Add(lbl, 0);

//                _peopleHistory.Enqueue(0);
//                _phoneHistory.Enqueue(0);
//                _sittingHistory.Enqueue(0);
//                _standingHistory.Enqueue(0);
//                _walkingHistory.Enqueue(0);
//                _rowHistory.Enqueue(0);
//            }

//            gunaChart1.Update();

//        }

//        private GunaLineDataset CreateDataset(string label, Color color)
//        {
//            return new GunaLineDataset
//            {
//                Label = label,
//                BorderColor = color,
//                BorderWidth = 2,
//                PointRadius = 0,

//            };
//        }

//        // ══════════════════════════════════════════════
//        // UMUMIY YANGILASH METODI (Form1 dan chaqiriladi)
//        // ══════════════════════════════════════════════
//        public void UpdateStats(int people, int phones, int sitting, int standing, int walking, int rows)
//        {
//            _people = people;
//            _phones = phones;
//            _sitting = sitting;
//            _standing = standing;
//            _walking = walking;
//            _rows = rows;

//            if (this.InvokeRequired)
//                this.Invoke((MethodInvoker)ApplyStats);
//            else
//                ApplyStats();
//        }

//        private void ApplyStats()
//        {
//            // ── TextBox lar ──
//            guna2TextBox1.Text = _people.ToString();
//            guna2TextBox2.Text = _phones.ToString();
//            guna2TextBox3.Text = _sitting.ToString();
//            guna2TextBox4.Text = _standing.ToString();
//            guna2TextBox5.Text = _walking.ToString();
//            guna2TextBox6.Text = _rows.ToString();

//            // ── Tarix yangilash ──
//            EnqueueValue(_peopleHistory, _people);
//            EnqueueValue(_phoneHistory, _phones);
//            EnqueueValue(_sittingHistory, _sitting);
//            EnqueueValue(_standingHistory, _standing);
//            EnqueueValue(_walkingHistory, _walking);
//            EnqueueValue(_rowHistory, _rows);

//            // ── Dataset nuqtalarini yangilash ──
//            RefreshDataset(_dsPeople, _peopleHistory);
//            RefreshDataset(_dsPhones, _phoneHistory);
//            RefreshDataset(_dsSitting, _sittingHistory);
//            RefreshDataset(_dsStanding, _standingHistory);
//            RefreshDataset(_dsWalking, _walkingHistory);
//            RefreshDataset(_dsRows, _rowHistory);

//            gunaChart1.Update();
//        }

//        private void EnqueueValue(Queue<int> queue, int value)
//        {
//            if (queue.Count >= MAX_POINTS)
//                queue.Dequeue();
//            queue.Enqueue(value);
//        }

//        //private void RefreshDataset(GunaLineDataset ds, Queue<int> history)
//        //{
//        //    ds.DataPoints.Clear();

//        //    int i = 0;
//        //    foreach (var v in history)
//        //    {
//        //        ds.DataPoints.Add(i.ToString(), v);
//        //        i++;
//        //    }

//        //    gunaChart1.Update();
//        //}

//        private void RefreshDataset(GunaLineDataset ds, Queue<int> history)
//        {
//            ds.DataPoints.Clear();

//            // X labellar (faqat muhim nuqtalar)
//            var xLabels = new string[MAX_POINTS];
//            for (int i = 0; i < MAX_POINTS; i++)
//                xLabels[i] = "";

//            xLabels[0] = "60s";
//            xLabels[30] = "30s";
//            xLabels[50] = "10s";
//            xLabels[59] = "0s";

//            int idx = 0;
//            foreach (var v in history)
//            {
//                ds.DataPoints.Add(xLabels[idx], v);
//                idx++;
//            }

//            gunaChart1.Update();
//        }

//        // ══════════════════════════════════════════════
//        // TEXTBOX EVENTS
//        // ══════════════════════════════════════════════
//        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
//        { if (int.TryParse(guna2TextBox1.Text, out int v)) _people = v; }

//        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
//        { if (int.TryParse(guna2TextBox2.Text, out int v)) _phones = v; }

//        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
//        { if (int.TryParse(guna2TextBox3.Text, out int v)) _sitting = v; }

//        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
//        { if (int.TryParse(guna2TextBox4.Text, out int v)) _standing = v; }

//        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
//        { if (int.TryParse(guna2TextBox5.Text, out int v)) _walking = v; }

//        private void guna2TextBox6_TextChanged(object sender, EventArgs e)
//        { if (int.TryParse(guna2TextBox6.Text, out int v)) _rows = v; }

//        // ══════════════════════════════════════════════
//        // ORQAGA TUGMA (agar dizaynerda btnBack bor bo'lsa)
//        // ══════════════════════════════════════════════
//        private void btnBack_Click(object sender, EventArgs e)
//        {
//            BackRequested?.Invoke(this, EventArgs.Empty);
//        }

//        // ── Paint eventlar ──
//        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
//        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
//        private void guna2Panel3_Paint(object sender, PaintEventArgs e) { }
//        private void guna2Panel4_Paint(object sender, PaintEventArgs e) { }
//        private void guna2Panel5_Paint(object sender, PaintEventArgs e) { }
//        private void gunaChart1_Load(object sender, EventArgs e)
//        {

//        }

//        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
//        {

//        }

//        private void out_guna2ImageButton1_Click(object sender, EventArgs e)
//        {
//            //   Bu button main_panel2_Paint    paneliga o'tish uchun ishlatiladi. 

//        }

//        private void formsPlot1_Load(object sender, EventArgs e)
//        {
//            // Umuman kerak emas

//        }
//    }
//}






using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.Charts.WinForms;

namespace CameraApplication.AllForms
{
    public partial class CameraControl1 : UserControl
    {
        // ── Joriy qiymatlar ──
        private int _people, _phones, _sitting, _standing, _walking, _rows;

        // ── GunaDoughnutDataset ──
        private GunaDoughnutDataset _doughnutDataset;

        // ── BackRequested event ──
        public event EventHandler BackRequested;

        public CameraControl1()
        {
            InitializeComponent();
        }

        private void CameraControl1_Load(object sender, EventArgs e)
        {
            InitializeChart();
        }

        // ══════════════════════════════════════════════
        // CHART SOZLASH
        // ══════════════════════════════════════════════
        private void InitializeChart()
        {
             chart_gunaDoughnutDataset1.DataPoints.Clear();
            gunaChart1.Datasets.Clear();

            _doughnutDataset = new GunaDoughnutDataset();
            _doughnutDataset.Label = "Statistika";

            // LPoint bilan DataPoint qo'shish
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Odamlar", Y = 0 });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Telefonlar", Y = 0});
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "O'tirgan", Y = 0 });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Tik", Y = 0 });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Yurib", Y = 0 });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Qatorlar", Y = 0 });

            gunaChart1.Datasets.Add(_doughnutDataset);
            gunaChart1.Update();


            //if (chart_gunaDoughnutDataset1 != null)
            //{
            //    chart_gunaDoughnutDataset1.DataPoints.Clear();
            //}

            //_doughnutDataset = new GunaDoughnutDataset();
            //_doughnutDataset.Label = "Statistika";

            //_doughnutDataset.DataPoints.Add(new LPoint { Label = "Odamlar", Y = 0 });
            //_doughnutDataset.DataPoints.Add(new LPoint { Label = "Telefonlar", Y = 0 });
            //_doughnutDataset.DataPoints.Add(new LPoint { Label = "O'tirgan", Y = 0 });
            //_doughnutDataset.DataPoints.Add(new LPoint { Label = "Tik", Y = 0 });
            //_doughnutDataset.DataPoints.Add(new LPoint { Label = "Yurib", Y = 0 });
            //_doughnutDataset.DataPoints.Add(new LPoint { Label = "Qatorlar", Y = 0 });

            //gunaChart1.Datasets.Add(_doughnutDataset);
            //gunaChart1.Update();
        }

        // ══════════════════════════════════════════════
        // UMUMIY YANGILASH METODI (Form1 dan chaqiriladi)
        // ══════════════════════════════════════════════
        public void UpdateStats(int people, int phones, int sitting, int standing, int walking, int rows)
        {
            _people = people;
            _phones = phones;
            _sitting = sitting;
            _standing = standing;
            _walking = walking;
            _rows = rows;

            if (this.InvokeRequired)
                this.Invoke((MethodInvoker)ApplyStats);
            else
                ApplyStats();
        }

        private void ApplyStats()
        {
            // ── TextBox lar ──
            guna2TextBox1.Text = _people.ToString();
            guna2TextBox2.Text = _phones.ToString();
            guna2TextBox3.Text = _sitting.ToString();
            guna2TextBox4.Text = _standing.ToString();
            guna2TextBox5.Text = _walking.ToString();
            guna2TextBox6.Text = _rows.ToString();

            // ── Doughnut yangilash ──
            _doughnutDataset.DataPoints.Clear();
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Odamlar", Y = _people });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Telefonlar", Y = _phones });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "O'tirgan", Y = _sitting });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Tik", Y = _standing });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Yurib", Y = _walking });
            _doughnutDataset.DataPoints.Add(new LPoint { Label = "Qatorlar", Y = _rows });

            gunaChart1.Update();
        }

        // ══════════════════════════════════════════════
        // TEXTBOX EVENTS
        // ══════════════════════════════════════════════
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        { if (int.TryParse(guna2TextBox1.Text, out int v)) _people = v; }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        { if (int.TryParse(guna2TextBox2.Text, out int v)) _phones = v; }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        { if (int.TryParse(guna2TextBox3.Text, out int v)) _sitting = v; }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        { if (int.TryParse(guna2TextBox4.Text, out int v)) _standing = v; }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        { if (int.TryParse(guna2TextBox5.Text, out int v)) _walking = v; }

        private void guna2TextBox6_TextChanged(object sender, EventArgs e)
        { if (int.TryParse(guna2TextBox6.Text, out int v)) _rows = v; }

        // ══════════════════════════════════════════════
        // ORQAGA TUGMA
        // ══════════════════════════════════════════════
        private void btnBack_Click(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        // ── Paint eventlar ──
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel3_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel4_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel5_Paint(object sender, PaintEventArgs e) { }
        private void gunaChart1_Load(object sender, EventArgs e) { }
        private void guna2HtmlLabel6_Click(object sender, EventArgs e) { }
        private void out_guna2ImageButton1_Click(object sender, EventArgs e) { }
        private void formsPlot1_Load(object sender, EventArgs e) { }
    }
}