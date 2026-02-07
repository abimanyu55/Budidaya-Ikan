using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Printing;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Budidaya_Ikan
{
    partial class Laporan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Laporan));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cboxBerat = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.bIDBDataSet1 = new Budidaya_Ikan_dotnet.BIDBDataSet1();
            this.label11 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtPelanggan = new System.Windows.Forms.TextBox();
            this.cboxKelompok = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtKuantitas = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtRekening = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cboxKategori = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.txtTanggal = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSetup = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnTransaksi = new System.Windows.Forms.Button();
            this.btnKelompok = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvLaporan = new System.Windows.Forms.DataGridView();
            this.LaporanID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KategoriIkanL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KelompokL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BeratIkanL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HargaKGL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kuantitas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rekening = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bIDBDataSet = new Budidaya_Ikan_dotnet.BIDBDataSet();
            this.label1 = new System.Windows.Forms.Label();
            this.cboxHarga = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource3 = new System.Windows.Forms.BindingSource(this.components);
            this.table_Setup3TableAdapter = new Budidaya_Ikan_dotnet.BIDBDataSet1TableAdapters.Table_Setup3TableAdapter();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.MediumPurple;
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCancel.Location = new System.Drawing.Point(771, 234);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(143, 37);
            this.btnCancel.TabIndex = 163;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Tomato;
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDelete.Location = new System.Drawing.Point(603, 234);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(143, 37);
            this.btnDelete.TabIndex = 162;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cboxBerat
            // 
            this.cboxBerat.DataSource = this.tableSetup3BindingSource2;
            this.cboxBerat.DisplayMember = "BeratIkan";
            this.cboxBerat.FormattingEnabled = true;
            this.cboxBerat.Location = new System.Drawing.Point(955, 117);
            this.cboxBerat.Name = "cboxBerat";
            this.cboxBerat.Size = new System.Drawing.Size(149, 26);
            this.cboxBerat.TabIndex = 160;
            this.cboxBerat.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource2
            // 
            this.tableSetup3BindingSource2.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource2.DataSource = this.bIDBDataSet1;
            // 
            // bIDBDataSet1
            // 
            this.bIDBDataSet1.DataSetName = "BIDBDataSet1";
            this.bIDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(423, 96);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(146, 18);
            this.label11.TabIndex = 156;
            this.label11.Text = "Nama Pelanggan";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(776, 158);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(83, 18);
            this.label15.TabIndex = 158;
            this.label15.Text = "Rekening";
            // 
            // txtPelanggan
            // 
            this.txtPelanggan.Location = new System.Drawing.Point(423, 117);
            this.txtPelanggan.Name = "txtPelanggan";
            this.txtPelanggan.Size = new System.Drawing.Size(149, 27);
            this.txtPelanggan.TabIndex = 157;
            // 
            // cboxKelompok
            // 
            this.cboxKelompok.DataSource = this.tableSetup3BindingSource1;
            this.cboxKelompok.DisplayMember = "Kelompok";
            this.cboxKelompok.FormattingEnabled = true;
            this.cboxKelompok.Location = new System.Drawing.Point(775, 117);
            this.cboxKelompok.Name = "cboxKelompok";
            this.cboxKelompok.Size = new System.Drawing.Size(149, 26);
            this.cboxKelompok.TabIndex = 155;
            this.cboxKelompok.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource1
            // 
            this.tableSetup3BindingSource1.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource1.DataSource = this.bIDBDataSet1;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(955, 95);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(94, 18);
            this.label9.TabIndex = 151;
            this.label9.Text = "Berat Ikan";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(597, 95);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 18);
            this.label7.TabIndex = 147;
            this.label7.Text = "Kategori Ikan";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(251, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 18);
            this.label6.TabIndex = 145;
            this.label6.Text = "Tanggal";
            // 
            // txtKuantitas
            // 
            this.txtKuantitas.Location = new System.Drawing.Point(598, 179);
            this.txtKuantitas.Name = "txtKuantitas";
            this.txtKuantitas.Size = new System.Drawing.Size(149, 27);
            this.txtKuantitas.TabIndex = 153;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdd.Location = new System.Drawing.Point(432, 234);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(143, 37);
            this.btnAdd.TabIndex = 161;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(775, 95);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 18);
            this.label8.TabIndex = 148;
            this.label8.Text = "Kelompok";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(598, 158);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(87, 18);
            this.label10.TabIndex = 152;
            this.label10.Text = "Kuantitas";
            // 
            // txtRekening
            // 
            this.txtRekening.Location = new System.Drawing.Point(776, 179);
            this.txtRekening.Name = "txtRekening";
            this.txtRekening.Size = new System.Drawing.Size(149, 27);
            this.txtRekening.TabIndex = 159;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(232, 51);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(187, 23);
            this.label14.TabIndex = 150;
            this.label14.Text = "Laporan Penjualan";
            // 
            // cboxKategori
            // 
            this.cboxKategori.DataSource = this.tableSetup3BindingSource;
            this.cboxKategori.DisplayMember = "KategoriIkan";
            this.cboxKategori.FormattingEnabled = true;
            this.cboxKategori.Location = new System.Drawing.Point(597, 117);
            this.cboxKategori.Name = "cboxKategori";
            this.cboxKategori.Size = new System.Drawing.Size(149, 26);
            this.cboxKategori.TabIndex = 149;
            this.cboxKategori.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource
            // 
            this.tableSetup3BindingSource.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource.DataSource = this.bIDBDataSet1;
            // 
            // txtTanggal
            // 
            this.txtTanggal.Location = new System.Drawing.Point(251, 116);
            this.txtTanggal.Name = "txtTanggal";
            this.txtTanggal.Size = new System.Drawing.Size(149, 27);
            this.txtTanggal.TabIndex = 146;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.btnExport);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnSetup);
            this.panel1.Controls.Add(this.btnLaporan);
            this.panel1.Controls.Add(this.btnTransaksi);
            this.panel1.Controls.Add(this.btnKelompok);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 637);
            this.panel1.TabIndex = 164;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(170, 104);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 54;
            this.pictureBox1.TabStop = false;
            // 
            // btnSetup
            // 
            this.btnSetup.BackColor = System.Drawing.Color.LightBlue;
            this.btnSetup.Location = new System.Drawing.Point(0, 143);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(200, 50);
            this.btnSetup.TabIndex = 88;
            this.btnSetup.Text = "Setup";
            this.btnSetup.UseVisualStyleBackColor = false;
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click);
            // 
            // btnLaporan
            // 
            this.btnLaporan.BackColor = System.Drawing.Color.LightBlue;
            this.btnLaporan.Location = new System.Drawing.Point(0, 352);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Size = new System.Drawing.Size(200, 50);
            this.btnLaporan.TabIndex = 91;
            this.btnLaporan.Text = "Laporan";
            this.btnLaporan.UseVisualStyleBackColor = false;
            // 
            // btnTransaksi
            // 
            this.btnTransaksi.BackColor = System.Drawing.Color.LightBlue;
            this.btnTransaksi.Location = new System.Drawing.Point(0, 211);
            this.btnTransaksi.Name = "btnTransaksi";
            this.btnTransaksi.Size = new System.Drawing.Size(200, 50);
            this.btnTransaksi.TabIndex = 89;
            this.btnTransaksi.Text = "Transaksi";
            this.btnTransaksi.UseVisualStyleBackColor = false;
            this.btnTransaksi.Click += new System.EventHandler(this.btnTransaksi_Click_1);
            // 
            // btnKelompok
            // 
            this.btnKelompok.BackColor = System.Drawing.Color.LightBlue;
            this.btnKelompok.Location = new System.Drawing.Point(0, 279);
            this.btnKelompok.Name = "btnKelompok";
            this.btnKelompok.Size = new System.Drawing.Size(200, 50);
            this.btnKelompok.TabIndex = 90;
            this.btnKelompok.Text = "Kelompok";
            this.btnKelompok.UseVisualStyleBackColor = false;
            this.btnKelompok.Click += new System.EventHandler(this.btnKelompok_Click_1);
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.panel6.Controls.Add(this.label5);
            this.panel6.Location = new System.Drawing.Point(200, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(943, 38);
            this.panel6.TabIndex = 165;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(11, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(373, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "Sistem Manajemen Keuangan Budidaya Ikan";
            // 
            // dgvLaporan
            // 
            this.dgvLaporan.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvLaporan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLaporan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.LaporanID,
            this.Tanggal,
            this.Pelanggan,
            this.KategoriIkanL,
            this.KelompokL,
            this.BeratIkanL,
            this.HargaKGL,
            this.Kuantitas,
            this.Rekening});
            this.dgvLaporan.Location = new System.Drawing.Point(251, 295);
            this.dgvLaporan.Name = "dgvLaporan";
            this.dgvLaporan.Size = new System.Drawing.Size(853, 330);
            this.dgvLaporan.TabIndex = 166;
            this.dgvLaporan.DoubleClick += new System.EventHandler(this.dgvLaporan_DoubleClick);
            // 
            // LaporanID
            // 
            this.LaporanID.DataPropertyName = "LaporanID";
            this.LaporanID.HeaderText = "LaporanID";
            this.LaporanID.Name = "LaporanID";
            this.LaporanID.Visible = false;
            // 
            // Tanggal
            // 
            this.Tanggal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Tanggal.DataPropertyName = "Tanggal";
            this.Tanggal.HeaderText = "Tanggal";
            this.Tanggal.Name = "Tanggal";
            this.Tanggal.Width = 96;
            // 
            // Pelanggan
            // 
            this.Pelanggan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Pelanggan.DataPropertyName = "Pelanggan";
            this.Pelanggan.HeaderText = "Pelanggan";
            this.Pelanggan.Name = "Pelanggan";
            this.Pelanggan.Width = 118;
            // 
            // KategoriIkanL
            // 
            this.KategoriIkanL.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.KategoriIkanL.DataPropertyName = "KategoriIkanL";
            this.KategoriIkanL.HeaderText = "Kategori Ikan";
            this.KategoriIkanL.Name = "KategoriIkanL";
            this.KategoriIkanL.Width = 132;
            // 
            // KelompokL
            // 
            this.KelompokL.DataPropertyName = "KelompokL";
            this.KelompokL.HeaderText = "Kelompok";
            this.KelompokL.Name = "KelompokL";
            // 
            // BeratIkanL
            // 
            this.BeratIkanL.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.BeratIkanL.DataPropertyName = "BeratIkanL";
            this.BeratIkanL.HeaderText = "Berat Ikan";
            this.BeratIkanL.Name = "BeratIkanL";
            this.BeratIkanL.Width = 77;
            // 
            // HargaKGL
            // 
            this.HargaKGL.DataPropertyName = "HargaKGL";
            this.HargaKGL.HeaderText = "Harga/KG";
            this.HargaKGL.Name = "HargaKGL";
            // 
            // Kuantitas
            // 
            this.Kuantitas.DataPropertyName = "Kuantitas";
            this.Kuantitas.HeaderText = "Kuantitas";
            this.Kuantitas.Name = "Kuantitas";
            // 
            // Rekening
            // 
            this.Rekening.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Rekening.DataPropertyName = "Rekening";
            this.Rekening.HeaderText = "Rekening";
            this.Rekening.Name = "Rekening";
            this.Rekening.Width = 108;
            // 
            // bIDBDataSet
            // 
            this.bIDBDataSet.DataSetName = "BIDBDataSet";
            this.bIDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(421, 158);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 18);
            this.label1.TabIndex = 167;
            this.label1.Text = "Harga/KG";
            // 
            // cboxHarga
            // 
            this.cboxHarga.DataSource = this.tableSetup3BindingSource3;
            this.cboxHarga.DisplayMember = "HargaKG";
            this.cboxHarga.FormattingEnabled = true;
            this.cboxHarga.Location = new System.Drawing.Point(423, 180);
            this.cboxHarga.Name = "cboxHarga";
            this.cboxHarga.Size = new System.Drawing.Size(149, 26);
            this.cboxHarga.TabIndex = 169;
            this.cboxHarga.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource3
            // 
            this.tableSetup3BindingSource3.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource3.DataSource = this.bIDBDataSet1;
            // 
            // table_Setup3TableAdapter
            // 
            this.table_Setup3TableAdapter.ClearBeforeFill = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(37, 480);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(108, 93);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 172;
            this.pictureBox2.TabStop = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.LimeGreen;
            this.btnExport.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExport.Location = new System.Drawing.Point(27, 588);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(143, 37);
            this.btnExport.TabIndex = 171;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 449);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 18);
            this.label2.TabIndex = 170;
            this.label2.Text = "Export Ke Excel";
            // 
            // Laporan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1143, 637);
            this.Controls.Add(this.cboxHarga);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvLaporan);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.cboxBerat);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtPelanggan);
            this.Controls.Add(this.cboxKelompok);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtKuantitas);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtRekening);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.cboxKategori);
            this.Controls.Add(this.txtTanggal);
            this.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Laporan";
            this.Text = "Laporan";
            this.Load += new System.EventHandler(this.Laporan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLaporan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnCancel;
        private Button btnDelete;
        private ComboBox cboxBerat;
        private Label label11;
        private Label label15;
        private TextBox txtPelanggan;
        private ComboBox cboxKelompok;
        private Label label9;
        private Label label7;
        private Label label6;
        private TextBox txtKuantitas;
        private Button btnAdd;
        private Label label8;
        private Label label10;
        private TextBox txtRekening;
        private Label label14;
        private ComboBox cboxKategori;
        private TextBox txtTanggal;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Button btnSetup;
        private Button btnLaporan;
        private Button btnTransaksi;
        private Button btnKelompok;
        private Panel panel6;
        private Label label5;
        private DataGridView dgvLaporan;
        private Budidaya_Ikan_dotnet.BIDBDataSet bIDBDataSet;
        private Label label1;
        private ComboBox cboxHarga;
        private Budidaya_Ikan_dotnet.BIDBDataSet1 bIDBDataSet1;
        private BindingSource tableSetup3BindingSource;
        private Budidaya_Ikan_dotnet.BIDBDataSet1TableAdapters.Table_Setup3TableAdapter table_Setup3TableAdapter;
        private BindingSource tableSetup3BindingSource2;
        private BindingSource tableSetup3BindingSource1;
        private BindingSource tableSetup3BindingSource3;
        private DataGridViewTextBoxColumn LaporanID;
        private DataGridViewTextBoxColumn Tanggal;
        private DataGridViewTextBoxColumn Pelanggan;
        private DataGridViewTextBoxColumn KategoriIkanL;
        private DataGridViewTextBoxColumn KelompokL;
        private DataGridViewTextBoxColumn BeratIkanL;
        private DataGridViewTextBoxColumn HargaKGL;
        private DataGridViewTextBoxColumn Kuantitas;
        private DataGridViewTextBoxColumn Rekening;
        private PictureBox pictureBox2;
        private Button btnExport;
        private Label label2;
    }
}