using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Budidaya_Ikan_dotnet;

namespace Budidaya_Ikan
{
    public partial class Laporan : Form
    {
        Table_Laporan3 laporanDB = new Table_Laporan3();

        public Laporan()
        {
            InitializeComponent();
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            Setup setupPage = new Setup();
            setupPage.Show();
            this.Close();
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            Transaksi transaksiPage = new Transaksi();
            // Menampilkan halaman Kelompok
            transaksiPage.Show();
            // (Opsional) Menyembunyikan halaman Setup saat pindah ke kelompokPage
            this.Close();
        }

        private void btnKelompok_Click(object sender, EventArgs e)
        {
            Kelompok kelompokPage = new Kelompok();
            kelompokPage.Show();
            this.Close();
        }

        private void btnTransaksi_Click_1(object sender, EventArgs e)
        {
            Transaksi transaksiPage = new Transaksi();
            // Menampilkan halaman Kelompok
            transaksiPage.Show();
            // (Opsional) Menyembunyikan halaman Setup saat pindah ke kelompokPage
            this.Close();
        }

        private void btnKelompok_Click_1(object sender, EventArgs e)
        {
            Kelompok kelompokPage = new Kelompok();
            kelompokPage.Show();
            this.Close();
        }

        private void Laporan_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'bIDBDataSet1.Table_Setup3' table. You can move, or remove it, as needed.
            this.table_Setup3TableAdapter.Fill(this.bIDBDataSet1.Table_Setup3);
            Clear();
            PopulateDataGridView();
        }

        void Clear()
        {
            txtTanggal.Text = txtPelanggan.Text = cboxKategori.Text = cboxKelompok.Text = cboxBerat.Text = cboxHarga.Text = txtKuantitas.Text = txtRekening.Text = "";
            btnAdd.Text = "Save";
            btnDelete.Enabled = false;
            laporanDB.LaporanID = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            laporanDB.Tanggal = txtTanggal.Text.Trim();
            laporanDB.Pelanggan = txtPelanggan.Text.Trim();
            laporanDB.KategoriIkanL = cboxKategori.Text.Trim();
            laporanDB.KelompokL = cboxKelompok.Text.Trim();
            laporanDB.BeratIkanL = cboxBerat.Text.Trim();
            laporanDB.HargaKGL = cboxHarga.Text.Trim();
            laporanDB.Kuantitas = txtKuantitas.Text.Trim();
            laporanDB.Rekening = txtRekening.Text.Trim();
            using (BIDBEntities DB = new BIDBEntities())
            {
                if (laporanDB.LaporanID == 0)//Insert
                    DB.Table_Laporan3.Add(laporanDB);
                else //Update
                    DB.Entry(laporanDB).State = EntityState.Modified;
                DB.SaveChanges();
            }
            Clear();
            PopulateDataGridView();
            MessageBox.Show("Berhasil Tersimpan");

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        void PopulateDataGridView()
        {
            dgvLaporan.AutoGenerateColumns = false;
            using (BIDBEntities DB = new BIDBEntities())
            {
                dgvLaporan.DataSource = DB.Table_Laporan3.ToList<Table_Laporan3>();
            }
        }

        private void dgvLaporan_DoubleClick(object sender, EventArgs e)
        {
            if (dgvLaporan.CurrentRow.Index != -1)
            {
                laporanDB.LaporanID = Convert.ToInt32(dgvLaporan.CurrentRow.Cells["LaporanID"].Value);
                using (BIDBEntities DB = new BIDBEntities())
                {
                    laporanDB = DB.Table_Laporan3.Where(x => x.LaporanID == laporanDB.LaporanID).FirstOrDefault();
                    txtTanggal.Text = laporanDB.Tanggal;
                    txtPelanggan.Text = laporanDB.Pelanggan;
                    cboxKategori.Text = laporanDB.KategoriIkanL;
                    cboxKelompok.Text = laporanDB.KelompokL;
                    cboxBerat.Text = laporanDB.BeratIkanL;
                    cboxHarga.Text = laporanDB.HargaKGL;
                    txtKuantitas.Text = laporanDB.Kuantitas;
                    txtRekening.Text = laporanDB.Rekening;
                }
                btnAdd.Text = "Update";
                btnDelete.Enabled = true;
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Item Ini ?", "Perhatian", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (BIDBEntities DB = new BIDBEntities())
                {
                    var entry = DB.Entry(laporanDB);
                    if (entry.State == EntityState.Detached)
                        DB.Table_Laporan3.Attach(laporanDB);
                    DB.Table_Laporan3.Remove(laporanDB);
                    DB.SaveChanges();
                    PopulateDataGridView();
                    Clear();
                    MessageBox.Show("Berhasil Terhapus");
                }
            }

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Application.Workbooks.Add(Type.Missing);

            for (int i = 1; i < dgvLaporan.Columns.Count + 1; i++)
            {
                excel.Cells[1, i] = dgvLaporan.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < dgvLaporan.Rows.Count; i++)
            {
                for (int j = 0; j < dgvLaporan.Columns.Count; j++)
                {
                    excel.Cells[i + 2, j + 1] = dgvLaporan.Rows[i].Cells[j].Value?.ToString();
                }
            }
            excel.Visible = true;
        }
    }
}
