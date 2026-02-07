using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Printing;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Budidaya_Ikan
{
    partial class Transaksi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Transaksi));
            this.btnCancel = new System.Windows.Forms.Button();
            this.dgvTransaksi = new System.Windows.Forms.DataGridView();
            this.TransaksiID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Barang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KategoriIkanT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HargaTR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Stok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Manufaktur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.btnSetup = new System.Windows.Forms.Button();
            this.txtManufaktur = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.cboxIkan = new System.Windows.Forms.ComboBox();
            this.tableSetup3BindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.bIDBDataSet1 = new Budidaya_Ikan_dotnet.BIDBDataSet1();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnTransaksi = new System.Windows.Forms.Button();
            this.txtHarga = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtBarang = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnKelompok = new System.Windows.Forms.Button();
            this.bIDBDataSet = new Budidaya_Ikan_dotnet.BIDBDataSet();
            this.tableSetup3BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.table_Setup3TableAdapter = new Budidaya_Ikan_dotnet.BIDBDataSet1TableAdapters.Table_Setup3TableAdapter();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaksi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet1)).BeginInit();
            this.panel6.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.MediumPurple;
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCancel.Location = new System.Drawing.Point(759, 199);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(143, 37);
            this.btnCancel.TabIndex = 137;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // dgvTransaksi
            // 
            this.dgvTransaksi.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransaksi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TransaksiID,
            this.Barang,
            this.KategoriIkanT,
            this.HargaTR,
            this.Stok,
            this.Manufaktur});
            this.dgvTransaksi.Location = new System.Drawing.Point(241, 269);
            this.dgvTransaksi.Name = "dgvTransaksi";
            this.dgvTransaksi.Size = new System.Drawing.Size(853, 347);
            this.dgvTransaksi.TabIndex = 134;
            this.dgvTransaksi.DoubleClick += new System.EventHandler(this.dgvTransaksi_DoubleClick);
            // 
            // TransaksiID
            // 
            this.TransaksiID.DataPropertyName = "TransaksiID";
            this.TransaksiID.HeaderText = "TransaksiID";
            this.TransaksiID.Name = "TransaksiID";
            this.TransaksiID.Visible = false;
            // 
            // Barang
            // 
            this.Barang.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Barang.DataPropertyName = "Barang";
            this.Barang.HeaderText = "Barang";
            this.Barang.Name = "Barang";
            this.Barang.Width = 90;
            // 
            // KategoriIkanT
            // 
            this.KategoriIkanT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.KategoriIkanT.DataPropertyName = "KaegoriIkanT";
            this.KategoriIkanT.HeaderText = "Kategori Ikan";
            this.KategoriIkanT.Name = "KategoriIkanT";
            this.KategoriIkanT.Width = 132;
            // 
            // HargaTR
            // 
            this.HargaTR.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.HargaTR.DataPropertyName = "HargaTR";
            this.HargaTR.HeaderText = "Harga";
            this.HargaTR.Name = "HargaTR";
            this.HargaTR.Width = 81;
            // 
            // Stok
            // 
            this.Stok.DataPropertyName = "Stok";
            this.Stok.HeaderText = "Stok";
            this.Stok.Name = "Stok";
            // 
            // Manufaktur
            // 
            this.Manufaktur.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Manufaktur.DataPropertyName = "Manufaktur";
            this.Manufaktur.HeaderText = "Manufaktur";
            this.Manufaktur.Name = "Manufaktur";
            this.Manufaktur.Width = 124;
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
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdd.Location = new System.Drawing.Point(420, 199);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(143, 37);
            this.btnAdd.TabIndex = 135;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Tomato;
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDelete.Location = new System.Drawing.Point(591, 199);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(143, 37);
            this.btnDelete.TabIndex = 136;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtStok
            // 
            this.txtStok.Location = new System.Drawing.Point(783, 124);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(149, 27);
            this.txtStok.TabIndex = 131;
            // 
            // btnSetup
            // 
            this.btnSetup.BackColor = System.Drawing.Color.LightBlue;
            this.btnSetup.Location = new System.Drawing.Point(0, 141);
            this.btnSetup.Name = "btnSetup";
            this.btnSetup.Size = new System.Drawing.Size(200, 50);
            this.btnSetup.TabIndex = 100;
            this.btnSetup.Text = "Setup";
            this.btnSetup.UseVisualStyleBackColor = false;
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click);
            // 
            // txtManufaktur
            // 
            this.txtManufaktur.Location = new System.Drawing.Point(955, 124);
            this.txtManufaktur.Name = "txtManufaktur";
            this.txtManufaktur.Size = new System.Drawing.Size(149, 27);
            this.txtManufaktur.TabIndex = 133;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(955, 103);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(99, 18);
            this.label10.TabIndex = 132;
            this.label10.Text = "Manufaktur";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(783, 103);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(44, 18);
            this.label9.TabIndex = 130;
            this.label9.Text = "Stok";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(232, 51);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(99, 23);
            this.label14.TabIndex = 129;
            this.label14.Text = "Transaksi";
            // 
            // cboxIkan
            // 
            this.cboxIkan.DataSource = this.tableSetup3BindingSource1;
            this.cboxIkan.DisplayMember = "KategoriIkan";
            this.cboxIkan.FormattingEnabled = true;
            this.cboxIkan.Location = new System.Drawing.Point(425, 125);
            this.cboxIkan.Name = "cboxIkan";
            this.cboxIkan.Size = new System.Drawing.Size(149, 26);
            this.cboxIkan.TabIndex = 128;
            this.cboxIkan.ValueMember = "SetupID";
            // 
            // tableSetup3BindingSource1
            // 
            this.tableSetup3BindingSource1.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource1.DataSource = this.bIDBDataSet1;
            // 
            // bIDBDataSet1
            // 
            this.bIDBDataSet1.DataSetName = "BIDBDataSet1";
            this.bIDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnLaporan
            // 
            this.btnLaporan.BackColor = System.Drawing.Color.LightBlue;
            this.btnLaporan.Location = new System.Drawing.Point(0, 350);
            this.btnLaporan.Name = "btnLaporan";
            this.btnLaporan.Size = new System.Drawing.Size(200, 50);
            this.btnLaporan.TabIndex = 103;
            this.btnLaporan.Text = "Laporan";
            this.btnLaporan.UseVisualStyleBackColor = false;
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click_1);
            // 
            // btnTransaksi
            // 
            this.btnTransaksi.BackColor = System.Drawing.Color.LightBlue;
            this.btnTransaksi.Location = new System.Drawing.Point(0, 209);
            this.btnTransaksi.Name = "btnTransaksi";
            this.btnTransaksi.Size = new System.Drawing.Size(200, 50);
            this.btnTransaksi.TabIndex = 101;
            this.btnTransaksi.Text = "Transaksi";
            this.btnTransaksi.UseVisualStyleBackColor = false;
            this.btnTransaksi.Click += new System.EventHandler(this.btnTransaksi_Click_1);
            // 
            // txtHarga
            // 
            this.txtHarga.Location = new System.Drawing.Point(603, 124);
            this.txtHarga.Name = "txtHarga";
            this.txtHarga.Size = new System.Drawing.Size(149, 27);
            this.txtHarga.TabIndex = 127;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(603, 103);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 18);
            this.label8.TabIndex = 126;
            this.label8.Text = "Harga";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(425, 103);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(119, 18);
            this.label7.TabIndex = 125;
            this.label7.Text = "Kategori Ikan";
            // 
            // txtBarang
            // 
            this.txtBarang.Location = new System.Drawing.Point(251, 124);
            this.txtBarang.Name = "txtBarang";
            this.txtBarang.Size = new System.Drawing.Size(149, 27);
            this.txtBarang.TabIndex = 124;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(251, 103);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 18);
            this.label6.TabIndex = 123;
            this.label6.Text = "Barang";
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.panel6.Controls.Add(this.label5);
            this.panel6.Location = new System.Drawing.Point(200, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(943, 38);
            this.panel6.TabIndex = 122;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.btnExport);
            this.panel1.Controls.Add(this.btnLaporan);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.btnTransaksi);
            this.panel1.Controls.Add(this.btnKelompok);
            this.panel1.Controls.Add(this.btnSetup);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 637);
            this.panel1.TabIndex = 121;
            // 
            // btnKelompok
            // 
            this.btnKelompok.BackColor = System.Drawing.Color.LightBlue;
            this.btnKelompok.Location = new System.Drawing.Point(0, 277);
            this.btnKelompok.Name = "btnKelompok";
            this.btnKelompok.Size = new System.Drawing.Size(200, 50);
            this.btnKelompok.TabIndex = 102;
            this.btnKelompok.Text = "Kelompok";
            this.btnKelompok.UseVisualStyleBackColor = false;
            this.btnKelompok.Click += new System.EventHandler(this.btnKelompok_Click_1);
            // 
            // bIDBDataSet
            // 
            this.bIDBDataSet.DataSetName = "BIDBDataSet";
            this.bIDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableSetup3BindingSource
            // 
            this.tableSetup3BindingSource.DataMember = "Table_Setup3";
            this.tableSetup3BindingSource.DataSource = this.bIDBDataSet1;
            // 
            // table_Setup3TableAdapter
            // 
            this.table_Setup3TableAdapter.ClearBeforeFill = true;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(42, 479);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(108, 93);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 175;
            this.pictureBox2.TabStop = false;
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.LimeGreen;
            this.btnExport.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExport.Location = new System.Drawing.Point(32, 587);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(143, 37);
            this.btnExport.TabIndex = 174;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 448);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 18);
            this.label2.TabIndex = 173;
            this.label2.Text = "Export Ke Excel";
            // 
            // Transaksi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1143, 637);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.dgvTransaksi);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.txtStok);
            this.Controls.Add(this.txtManufaktur);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.cboxIkan);
            this.Controls.Add(this.txtHarga);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtBarang);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Transaksi";
            this.Text = "Transaksi";
            this.Load += new System.EventHandler(this.Transaksi_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransaksi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet1)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bIDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSetup3BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnCancel;
        private DataGridView dgvTransaksi;
        private Label label5;
        private PictureBox pictureBox1;
        private Button btnAdd;
        private Button btnDelete;
        private TextBox txtStok;
        private Button btnSetup;
        private TextBox txtManufaktur;
        private Label label10;
        private Label label9;
        private Label label14;
        private ComboBox cboxIkan;
        private Button btnLaporan;
        private Button btnTransaksi;
        private TextBox txtHarga;
        private Label label8;
        private Label label7;
        private TextBox txtBarang;
        private Label label6;
        private Panel panel6;
        private Panel panel1;
        private Button btnKelompok;
        private Budidaya_Ikan_dotnet.BIDBDataSet bIDBDataSet;
        private Budidaya_Ikan_dotnet.BIDBDataSet1 bIDBDataSet1;
        private BindingSource tableSetup3BindingSource;
        private Budidaya_Ikan_dotnet.BIDBDataSet1TableAdapters.Table_Setup3TableAdapter table_Setup3TableAdapter;
        private BindingSource tableSetup3BindingSource1;
        private DataGridViewTextBoxColumn TransaksiID;
        private DataGridViewTextBoxColumn Barang;
        private DataGridViewTextBoxColumn KategoriIkanT;
        private DataGridViewTextBoxColumn HargaTR;
        private DataGridViewTextBoxColumn Stok;
        private DataGridViewTextBoxColumn Manufaktur;
        private PictureBox pictureBox2;
        private Button btnExport;
        private Label label2;
    }
}