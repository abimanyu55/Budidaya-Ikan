using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Printing;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Budidaya_Ikan
{
    partial class Kelompok
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Kelompok));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnTransaksi = new System.Windows.Forms.Button();
            this.btnKelompok = new System.Windows.Forms.Button();
            this.btnSetup = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtBibitEkor = new System.Windows.Forms.TextBox();
            this.txtKematian = new System.Windows.Forms.TextBox();
            this.cboxKelompok = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bIDBDataSet1 = new Budidaya_Ikan_dotnet.BIDBDataSet1();
            this.dgvKelompok = new System.Windows.Forms.DataGridView();
            this.KelompokID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KelompokK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KategoriIkanK = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BibitEkor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BibitKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SiklusBulan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SiklusAwal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SiklusAkhir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PresenMati = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PresenProduktif = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label9 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.cboxKategori = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.txtPeriode = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtAwal = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBibitKG = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAkhir = new System.Windows.Forms.TextBox();
            this.txtProduktif = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.bIDBDataSet = new Budidaya_Ikan_dotnet.BIDBDataSet();
            this.table_Setup3TableAdapter = new Budidaya_Ikan_dotnet.BIDBDataSet1TableAdapters.Table_Setup3TableAdapter();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKelompok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource1)).BeginInit();
            this.panel6.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(170, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 54;
            this.pictureBox1.TabStop = false;
            // 
            // btnTransaksi
            // 
            this.btnTransaksi.BackColor = System.Drawing.Color.LightBlue;
            this.btnTransaksi.Location = new System.Drawing.Point(0, 210);
            this.btnTransaksi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTransaksi.Name = "btnTransaksi";
            this.btnTransaksi.Size = new System.Drawing.Size(200, 50);
            this.btnTransaksi.TabIndex = 161;
            this.btnTransaksi.Text = "Transaksi";
            this.btnTransaksi.UseVisualStyleBackColor = false;
            this.btnTransaksi.Click += new System.EventHandler(this.btnTransaksi_Click_1);
            // 
            // btnKelompok
            // 
            this.btnKelompok.BackColor = System.Drawing.Color.LightBlue;
            this.btnKelompok.Location = new System.Drawing.Point(0, 278);
            this.btnKelompok.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnKelompok.Name = "btnKelompok";
            this.btnKelompok.Size = new System.Drawing.Size(200, 50);
            this.btnKelompok.TabIndex = 162;
            this.btnKelompok.Text = "Kelompok";
            this.btnKelompok.UseVisualStyleBackColor = false;
            // 
            // btnSetup
            // 
            this.btnSetup.BackColor = System.Drawing.Color.LightBlue;
            this.btnSetup.Location = new System.Drawing.Point(0, 142);
            this.btnSetup.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(200, 50);
            this.btnSetup.TabIndex = 160;
            this.btnSetup.Text = "Setup";
            this.btnSetup.UseVisualStyleBackColor = false;
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Tomato;
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDelete.Location = new System.Drawing.Point(614, 246);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(143, 37);
            this.btnDelete.TabIndex = 181;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnLaporan
            // 
            this.btnLaporan.BackColor = System.Drawing.Color.LightBlue;
            this.btnLaporan.Location = new System.Drawing.Point(0, 351);
            this.btnLaporan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Size = new System.Drawing.Size(200, 50);
            this.btnLaporan.TabIndex = 163;
            this.btnLaporan.Text = "Laporan";
            this.btnLaporan.UseVisualStyleBackColor = false;
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click_1);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdd.Location = new System.Drawing.Point(443, 246);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(143, 37);
            this.btnAdd.TabIndex = 180;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(600, 96);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(140, 21);
            this.label11.TabIndex = 175;
            this.label11.Text = "Jumlah Bibit (Ekor)";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(725, 164);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(236, 21);
            this.label15.TabIndex = 177;
            this.label15.Text = "Presentase Tingkat Kematian (%)";
            // 
            // txtBibitEkor
            // 
            this.txtBibitEkor.Location = new System.Drawing.Point(600, 117);
            this.txtBibitEkor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBibitEkor.Name = "txtBibitEkor";
            this.txtBibitEkor.Size = new System.Drawing.Size(149, 29);
            this.txtBibitEkor.TabIndex = 176;
            // 
            // txtKematian
            // 
            this.txtKematian.Location = new System.Drawing.Point(769, 186);
            this.txtKematian.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtKematian.Name = "txtKematian";
            this.txtKematian.Size = new System.Drawing.Size(149, 29);
            this.txtKematian.TabIndex = 178;
            // 
            // cboxKelompok
            // 
            this.cboxKelompok.DataSource = this.tableSetup3BindingSource;
            this.cboxKelompok.DisplayMember = "Kelompok";
            this.cboxKelompok.FormattingEnabled = true;
            this.cboxKelompok.Location = new System.Drawing.Point(232, 117);
            this.cboxKelompok.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboxKelompok.Name = "cboxKelompok";
            this.cboxKelompok.Size = new System.Drawing.Size(149, 29);
            this.cboxKelompok.TabIndex = 174;
            this.cboxKelompok.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource
            // 
            this.tableSetup3BindingSource.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource.DataSource = this.bIDBDataSet1;
            // 
            // bIDBDataSet1
            // 
            this.bIDBDataSet1.DataSetName = "BIDBDataSet1";
            this.bIDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dgvKelompok
            // 
            this.dgvKelompok.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvKelompok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKelompok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.KelompokID,
            this.KelompokK,
            this.KategoriIkanK,
            this.BibitEkor,
            this.BibitKG,
            this.SiklusBulan,
            this.SiklusAwal,
            this.SiklusAkhir,
            this.PresenMati,
            this.PresenProduktif});
            this.dgvKelompok.Location = new System.Drawing.Point(251, 295);
            this.dgvKelompok.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvKelompok.Name = "dgvKelompok";
            this.dgvKelompok.Size = new System.Drawing.Size(853, 330);
            this.dgvKelompok.TabIndex = 173;
            this.dgvKelompok.DoubleClick += new System.EventHandler(this.dgvKelompok_DoubleClick);
            // 
            // KelompokID
            // 
            this.KelompokID.DataPropertyName = "KelompokID";
            this.KelompokID.HeaderText = "KelompokID";
            this.KelompokID.Name = "KelompokID";
            this.KelompokID.Visible = false;
            // 
            // KelompokK
            // 
            this.KelompokK.DataPropertyName = "KelompokK";
            this.KelompokK.HeaderText = "Kelompok";
            this.KelompokK.Name = "KelompokK";
            // 
            // KategoriIkanK
            // 
            this.KategoriIkanK.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.KategoriIkanK.DataPropertyName = "KategorikanK";
            this.KategoriIkanK.HeaderText = "Kategori Ikan";
            this.KategoriIkanK.Name = "KategoriIkanK";
            this.KategoriIkanK.Width = 115;
            // 
            // BibitEkor
            // 
            this.BibitEkor.DataPropertyName = "BibitEkor";
            this.BibitEkor.HeaderText = "Bibit Ekor";
            this.BibitEkor.Name = "BibitEkor";
            // 
            // BibitKG
            // 
            this.BibitKG.DataPropertyName = "BibitKG";
            this.BibitKG.HeaderText = "Bibit KG";
            this.BibitKG.Name = "BibitKG";
            // 
            // SiklusBulan
            // 
            this.SiklusBulan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.SiklusBulan.DataPropertyName = "SiklusBulan";
            this.SiklusBulan.HeaderText = "Periode Siklus";
            this.SiklusBulan.Name = "SiklusBulan";
            this.SiklusBulan.Width = 121;
            // 
            // SiklusAwal
            // 
            this.SiklusAwal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.SiklusAwal.DataPropertyName = "SiklusAwal";
            this.SiklusAwal.HeaderText = "Awal Siklus";
            this.SiklusAwal.Name = "SiklusAwal";
            this.SiklusAwal.Width = 105;
            // 
            // SiklusAkhir
            // 
            this.SiklusAkhir.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.SiklusAkhir.DataPropertyName = "SiklusAkhir";
            this.SiklusAkhir.HeaderText = "Akhir Siklus";
            this.SiklusAkhir.Name = "SiklusAkhir";
            this.SiklusAkhir.Width = 107;
            // 
            // PresenMati
            // 
            this.PresenMati.DataPropertyName = "PresenMati";
            this.PresenMati.HeaderText = "Presentase Kematian";
            this.PresenMati.Name = "PresenMati";
            // 
            // PresenProduktif
            // 
            this.PresenProduktif.DataPropertyName = "PresenProduktif";
            this.PresenProduktif.HeaderText = "Presentasi Produktif";
            this.PresenProduktif.Name = "PresenProduktif";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(966, 164);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(180, 21);
            this.label9.TabIndex = 170;
            this.label9.Text = "Presentase Produktif (%)";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(232, 51);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(104, 23);
            this.label14.TabIndex = 169;
            this.label14.Text = "Kelompok";
            // 
            // cboxKategori
            // 
            this.cboxKategori.DataSource = this.tableSetup3BindingSource1;
            this.cboxKategori.DisplayMember = "KategoriIkan";
            this.cboxKategori.FormattingEnabled = true;
            this.cboxKategori.Location = new System.Drawing.Point(412, 117);
            this.cboxKategori.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboxKategori.Name = "cboxKategori";
            this.cboxKategori.Size = new System.Drawing.Size(149, 29);
            this.cboxKategori.TabIndex = 168;
            this.cboxKategori.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource1
            // 
            this.tableSetup3BindingSource1.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource1.DataSource = this.bIDBDataSet1;
            // 
            // txtPeriode
            // 
            this.txtPeriode.Location = new System.Drawing.Point(964, 117);
            this.txtPeriode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPeriode.Name = "txtPeriode";
            this.txtPeriode.Size = new System.Drawing.Size(149, 29);
            this.txtPeriode.TabIndex = 165;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(232, 164);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(230, 21);
            this.label10.TabIndex = 171;
            this.label10.Text = "Bulan Awal Siklus Pemeliharaan";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(232, 94);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 21);
            this.label8.TabIndex = 167;
            this.label8.Text = "Kelompok";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.panel6.Controls.Add(this.label5);
            this.panel6.Location = new System.Drawing.Point(200, 0);
            this.panel6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(943, 38);
            this.panel6.TabIndex = 163;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(317, 21);
            this.label5.TabIndex = 0;
            this.label5.Text = "Sistem Manajemen Keuangan Budidaya Ikan";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(412, 94);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 21);
            this.label7.TabIndex = 166;
            this.label7.Text = "Kategori Ikan";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(964, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(160, 21);
            this.label6.TabIndex = 164;
            this.label6.Text = "Periode Siklus (Bulan)";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.btnExport);
            this.panel1.Controls.Add(this.btnLaporan);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.btnTransaksi);
            this.panel1.Controls.Add(this.btnKelompok);
            this.panel1.Controls.Add(this.btnSetup);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 637);
            this.panel1.TabIndex = 162;
            // 
            // txtAwal
            // 
            this.txtAwal.Location = new System.Drawing.Point(270, 188);
            this.txtAwal.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAwal.Name = "txtAwal";
            this.txtAwal.Size = new System.Drawing.Size(149, 29);
            this.txtAwal.TabIndex = 172;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(785, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 21);
            this.label1.TabIndex = 182;
            this.label1.Text = "Jumlah Bibit (KG)";
            // 
            // txtBibitKG
            // 
            this.txtBibitKG.Location = new System.Drawing.Point(785, 117);
            this.txtBibitKG.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBibitKG.Name = "txtBibitKG";
            this.txtBibitKG.Size = new System.Drawing.Size(149, 29);
            this.txtBibitKG.TabIndex = 183;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(478, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(233, 21);
            this.label2.TabIndex = 184;
            this.label2.Text = "Bulan Akhir Siklus Pemeliharaan";
            // 
            // txtAkhir
            // 
            this.txtAkhir.Location = new System.Drawing.Point(523, 186);
            this.txtAkhir.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAkhir.Name = "txtAkhir";
            this.txtAkhir.Size = new System.Drawing.Size(149, 29);
            this.txtAkhir.TabIndex = 185;
            // 
            // txtProduktif
            // 
            this.txtProduktif.Location = new System.Drawing.Point(966, 188);
            this.txtProduktif.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtProduktif.Name = "txtProduktif";
            this.txtProduktif.Size = new System.Drawing.Size(149, 29);
            this.txtProduktif.TabIndex = 186;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.MediumPurple;
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCancel.Location = new System.Drawing.Point(785, 246);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(143, 37);
            this.btnCancel.TabIndex = 187;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // bIDBDataSet
            // 
            this.bIDBDataSet.DataSetName = "BIDBDataSet";
            this.bIDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // table_Setup3TableAdapter
            // 
            this.table_Setup3TableAdapter.ClearBeforeFill = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(41, 477);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(108, 93);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 190;
            this.pictureBox2.TabStop = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.LimeGreen;
            this.btnExport.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExport.Location = new System.Drawing.Point(31, 585);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(143, 37);
            this.btnExport.TabIndex = 189;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 446);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 18);
            this.label3.TabIndex = 188;
            this.label3.Text = "Export Ke Excel";
            // 
            // Kelompok
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1143, 637);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.txtProduktif);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtAkhir);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBibitKG);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtBibitEkor);
            this.Controls.Add(this.txtKematian);
            this.Controls.Add(this.cboxKelompok);
            this.Controls.Add(this.dgvKelompok);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.cboxKategori);
            this.Controls.Add(this.txtPeriode);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtAwal);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Kelompok";
            this.Text = "Kelompok";
            this.Load += new System.EventHandler(this.Kelompok_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKelompok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource1)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnTransaksi;
        private Button btnKelompok;
        private Button btnSetup;
        private Button btnDelete;
        private Button btnLaporan;
        private Button btnAdd;
        private Label label11;
        private Label label15;
        private TextBox txtBibitEkor;
        private TextBox txtKematian;
        private ComboBox cboxKelompok;
        private DataGridView dgvKelompok;
        private Label label9;
        private Label label14;
        private ComboBox cboxKategori;
        private TextBox txtPeriode;
        private Label label10;
        private Label label8;
        private Panel panel6;
        private Label label5;
        private Label label7;
        private Label label6;
        private Panel panel1;
        private TextBox txtAwal;
        private Label label1;
        private TextBox txtBibitKG;
        private Label label2;
        private TextBox txtAkhir;
        private TextBox txtProduktif;
        private Button btnCancel;
        private Budidaya_Ikan_dotnet.BIDBDataSet bIDBDataSet;
        private Budidaya_Ikan_dotnet.BIDBDataSet1 bIDBDataSet1;
        private BindingSource tableSetup3BindingSource;
        private Budidaya_Ikan_dotnet.BIDBDataSet1TableAdapters.Table_Setup3TableAdapter table_Setup3TableAdapter;
        private BindingSource tableSetup3BindingSource1;
        private DataGridViewTextBoxColumn KelompokID;
        private DataGridViewTextBoxColumn KelompokK;
        private DataGridViewTextBoxColumn KategoriIkanK;
        private DataGridViewTextBoxColumn BibitEkor;
        private DataGridViewTextBoxColumn BibitKG;
        private DataGridViewTextBoxColumn SiklusBulan;
        private DataGridViewTextBoxColumn SiklusAwal;
        private DataGridViewTextBoxColumn SiklusAkhir;
        private DataGridViewTextBoxColumn PresenMati;
        private DataGridViewTextBoxColumn PresenProduktif;
        private PictureBox pictureBox2;
        private Button btnExport;
        private Label label3;
    }
}