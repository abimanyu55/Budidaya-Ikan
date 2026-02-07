using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Printing;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Budidaya_Ikan
{
    partial class Setup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setup));
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSetup = new System.Windows.Forms.Button();
            this.btnLaporan = new System.Windows.Forms.Button();
            this.btnTransaksi = new System.Windows.Forms.Button();
            this.btnKelompok = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvSetup = new System.Windows.Forms.DataGridView();
            this.SetupID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KategoriIkan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BeratIkan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HargaKG = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kelompok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label9 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtHargaKG = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtBerat = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.txtKategori = new System.Windows.Forms.TextBox();
            this.panel6 = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtKelompok = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Tomato;
            this.btnDelete.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDelete.Location = new System.Drawing.Point(420, 258);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(143, 37);
            this.btnDelete.TabIndex = 106;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            this.btnSetup.Click += new System.EventHandler(this.btnSetup_Click_1);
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
            this.btnLaporan.Click += new System.EventHandler(this.btnLaporan_Click_1);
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
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdd.Location = new System.Drawing.Point(249, 258);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(143, 37);
            this.btnAdd.TabIndex = 105;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvSetup
            // 
            this.dgvSetup.AllowUserToDeleteRows = false;
            this.dgvSetup.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvSetup.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSetup.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SetupID,
            this.KategoriIkan,
            this.BeratIkan,
            this.HargaKG,
            this.Kelompok});
            this.dgvSetup.Location = new System.Drawing.Point(627, 122);
            this.dgvSetup.Name = "dgvSetup";
            this.dgvSetup.ReadOnly = true;
            this.dgvSetup.Size = new System.Drawing.Size(490, 456);
            this.dgvSetup.TabIndex = 103;
            this.dgvSetup.DoubleClick += new System.EventHandler(this.dgvSetup_DoubleClick);
            // 
            // SetupID
            // 
            this.SetupID.DataPropertyName = "SetupID";
            this.SetupID.HeaderText = "SetupID";
            this.SetupID.Name = "SetupID";
            this.SetupID.ReadOnly = true;
            this.SetupID.Visible = false;
            // 
            // KategoriIkan
            // 
            this.KategoriIkan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.KategoriIkan.DataPropertyName = "KategoriIkan";
            this.KategoriIkan.HeaderText = "Kategori Ikan";
            this.KategoriIkan.Name = "KategoriIkan";
            this.KategoriIkan.ReadOnly = true;
            this.KategoriIkan.Width = 132;
            // 
            // BeratIkan
            // 
            this.BeratIkan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.BeratIkan.DataPropertyName = "BeratIkan";
            this.BeratIkan.HeaderText = "Berat Ikan";
            this.BeratIkan.Name = "BeratIkan";
            this.BeratIkan.ReadOnly = true;
            this.BeratIkan.Width = 77;
            // 
            // HargaKG
            // 
            this.HargaKG.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.HargaKG.DataPropertyName = "HargaKG";
            this.HargaKG.HeaderText = "Harga/KG";
            this.HargaKG.Name = "HargaKG";
            this.HargaKG.ReadOnly = true;
            this.HargaKG.Width = 111;
            // 
            // Kelompok
            // 
            this.Kelompok.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Kelompok.DataPropertyName = "Kelompok";
            this.Kelompok.HeaderText = "Kelompok";
            this.Kelompok.Name = "Kelompok";
            this.Kelompok.ReadOnly = true;
            this.Kelompok.Width = 112;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(251, 122);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(119, 18);
            this.label9.TabIndex = 101;
            this.label9.Text = "Kategori Ikan";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(232, 51);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(65, 23);
            this.label14.TabIndex = 100;
            this.label14.Text = "Setup";
            // 
            // txtHargaKG
            // 
            this.txtHargaKG.Location = new System.Drawing.Point(249, 211);
            this.txtHargaKG.Name = "txtHargaKG";
            this.txtHargaKG.Size = new System.Drawing.Size(149, 27);
            this.txtHargaKG.TabIndex = 99;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(249, 190);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 18);
            this.label8.TabIndex = 98;
            this.label8.Text = "Harga/KG";
            // 
            // txtBerat
            // 
            this.txtBerat.Location = new System.Drawing.Point(420, 143);
            this.txtBerat.Name = "txtBerat";
            this.txtBerat.Size = new System.Drawing.Size(149, 27);
            this.txtBerat.TabIndex = 97;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(420, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(137, 18);
            this.label6.TabIndex = 96;
            this.label6.Text = "Berat Ikan (KG)";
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
            this.panel1.TabIndex = 94;
            // 
            // txtKategori
            // 
            this.txtKategori.Location = new System.Drawing.Point(251, 143);
            this.txtKategori.Name = "txtKategori";
            this.txtKategori.Size = new System.Drawing.Size(149, 27);
            this.txtKategori.TabIndex = 102;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.panel6.Controls.Add(this.label5);
            this.panel6.Location = new System.Drawing.Point(200, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(943, 38);
            this.panel6.TabIndex = 95;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.MediumPurple;
            this.btnCancel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCancel.Location = new System.Drawing.Point(330, 317);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(143, 37);
            this.btnCancel.TabIndex = 107;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtKelompok
            // 
            this.txtKelompok.Location = new System.Drawing.Point(420, 211);
            this.txtKelompok.Name = "txtKelompok";
            this.txtKelompok.Size = new System.Drawing.Size(149, 27);
            this.txtKelompok.TabIndex = 108;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(417, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 18);
            this.label1.TabIndex = 109;
            this.label1.Text = "Kelompok";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(41, 466);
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
            this.btnExport.Location = new System.Drawing.Point(31, 574);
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
            this.label2.Location = new System.Drawing.Point(34, 435);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 18);
            this.label2.TabIndex = 173;
            this.label2.Text = "Export Ke Excel";
            // 
            // Setup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1143, 637);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtKelompok);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvSetup);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtHargaKG);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtBerat);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtKategori);
            this.Controls.Add(this.panel6);
            this.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Setup";
            this.Text = "Setup";
            this.Load += new System.EventHandler(this.Setup_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSetup)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnDelete;
        private Button btnSetup;
        private Button btnLaporan;
        private Button btnTransaksi;
        private Button btnKelompok;
        private Button btnAdd;
        private DataGridView dgvSetup;
        private Label label9;
        private Label label14;
        private TextBox txtHargaKG;
        private Label label8;
        private TextBox txtBerat;
        private Label label6;
        private Label label5;
        private PictureBox pictureBox1;
        private Panel panel1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox txtKategori;
        private Panel panel6;
        private Button btnCancel;
        private TextBox txtKelompok;
        private Label label1;
        private DataGridViewTextBoxColumn SetupID;
        private DataGridViewTextBoxColumn KategoriIkan;
        private DataGridViewTextBoxColumn BeratIkan;
        private DataGridViewTextBoxColumn HargaKG;
        private DataGridViewTextBoxColumn Kelompok;
        private PictureBox pictureBox2;
        private Button btnExport;
        private Label label2;
    }
}