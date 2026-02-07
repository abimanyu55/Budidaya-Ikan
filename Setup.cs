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
    public partial class Setup : Form
    {
        Table_Setup3 setupDB = new Table_Setup3();

        public Setup()
        {
            InitializeComponent();
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            //no need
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

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            Laporan laporanPage = new Laporan();
            laporanPage.Show();
            this.Close();
        }

        private void btnSetup_Click_1(object sender, EventArgs e)
        {
            //no need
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

        private void btnLaporan_Click_1(object sender, EventArgs e)
        {
            Laporan laporanPage = new Laporan();
            laporanPage.Show();
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        void Clear()
        {
            txtKategori.Text = txtBerat.Text = txtHargaKG.Text = txtKelompok.Text = "";
            btnAdd.Text = "Save";
            btnDelete.Enabled = false;
            setupDB.SetupID = 0;
        }

        private void Setup_Load(object sender, EventArgs e)
        {
            Clear();
            PopulateDataGridView();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            setupDB.KategoriIkan = txtKategori.Text.Trim();
            setupDB.BeratIkan = txtBerat.Text.Trim();
            setupDB.HargaKG = txtHargaKG.Text.Trim();
            setupDB.Kelompok = txtKelompok.Text.Trim();
            using (BIDBEntities DB = new BIDBEntities())
            {
                if (setupDB.SetupID == 0)//Insert
                    DB.Table_Setup3.Add(setupDB);
                else //Update
                    DB.Entry(setupDB).State = EntityState.Modified;
                DB.SaveChanges();
            }
            Clear();
            PopulateDataGridView();
            MessageBox.Show("Berhasil Tersimpan");
        }

        void PopulateDataGridView()
        {
            dgvSetup.AutoGenerateColumns = false;
            using (BIDBEntities DB = new BIDBEntities())
            {
                dgvSetup.DataSource = DB.Table_Setup3.ToList<Table_Setup3>();
            }
        }

        private void dgvSetup_DoubleClick(object sender, EventArgs e)
        {
            if (dgvSetup.CurrentRow.Index != -1)
            {
                setupDB.SetupID = Convert.ToInt32(dgvSetup.CurrentRow.Cells["SetupID"].Value);
                using (BIDBEntities DB = new BIDBEntities())
                {
                    setupDB = DB.Table_Setup3.Where(x => x.SetupID == setupDB.SetupID).FirstOrDefault();
                    txtKategori.Text = setupDB.KategoriIkan;
                    txtBerat.Text = setupDB.BeratIkan;
                    txtHargaKG.Text = setupDB.HargaKG;
                    txtKelompok.Text = setupDB.Kelompok;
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
                    var entry = DB.Entry(setupDB);
                    if (entry.State == EntityState.Detached)
                        DB.Table_Setup3.Attach(setupDB);
                    DB.Table_Setup3.Remove(setupDB);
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

            for (int i = 1; i < dgvSetup.Columns.Count +1; i++)
            {
                excel.Cells[1, i] = dgvSetup.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < dgvSetup.Rows.Count; i++)
            {
                for (int j = 0; j < dgvSetup.Columns.Count; j++)
                {
                    excel.Cells[i + 2, j + 1] = dgvSetup.Rows[i].Cells[j].Value?.ToString();
                }
            }
            excel.Visible = true;
        }
    }
}
