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
    public partial class Kelompok : Form
    {
        Table_Kelompok2 kelompokDB = new Table_Kelompok2();

        public Kelompok()
        {
            InitializeComponent();
        }

        void Clear()
        {
            cboxKelompok.Text = cboxKategori.Text = txtBibitEkor.Text = txtBibitKG.Text = txtPeriode.Text = txtAwal.Text = txtAkhir.Text = txtKematian.Text = txtProduktif.Text = "";
            btnAdd.Text = "Save";
            btnDelete.Enabled = false;
            kelompokDB.KelompokID = 0;
        }


        private void Kelompok_Load(object sender, EventArgs e)
        {
            //pindah kebawah
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //pindah kebawah
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //pindah kebawah
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            //pindah kebawah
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

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            Laporan laporanPage = new Laporan();
            laporanPage.Show();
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

        private void btnLaporan_Click_1(object sender, EventArgs e)
        {
            Laporan laporanPage = new Laporan();
            laporanPage.Show();
            this.Close();
        }

        void PopulateDataGridView()
        {
            dgvKelompok.AutoGenerateColumns = false;
            using (BIDBEntities DB = new BIDBEntities())
            {
                dgvKelompok.DataSource = DB.Table_Kelompok2.ToList<Table_Kelompok2>();
            }
        }

        private void dgvKelompok_DoubleClick(object sender, EventArgs e)
        {
            if (dgvKelompok.CurrentRow.Index != -1)
            {
                kelompokDB.KelompokID = Convert.ToInt32(dgvKelompok.CurrentRow.Cells["KelompokID"].Value);
                using (BIDBEntities DB = new BIDBEntities())
                {
                    kelompokDB = DB.Table_Kelompok2.Where(x => x.KelompokID == kelompokDB.KelompokID).FirstOrDefault();
                    cboxKelompok.Text = kelompokDB.KelompokK;
                    cboxKategori.Text = kelompokDB.KategorikanK;
                    txtBibitEkor.Text = kelompokDB.BibitEkor;
                    txtBibitKG.Text = kelompokDB.BibitKG;
                    txtPeriode.Text = kelompokDB.SiklusBulan;
                    txtAwal.Text = kelompokDB.SiklusAwal;
                    txtAkhir.Text = kelompokDB.SiklusAkhir;
                    txtKematian.Text = kelompokDB.PresenMati;
                    txtProduktif.Text = kelompokDB.PresenProduktif;
                }
                btnAdd.Text = "Update";
                btnDelete.Enabled = true;

            }
        }

        private void Kelompok_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'bIDBDataSet1.Table_Setup3' table. You can move, or remove it, as needed.
            this.table_Setup3TableAdapter.Fill(this.bIDBDataSet1.Table_Setup3);
            Clear();
            PopulateDataGridView();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            kelompokDB.KelompokK = cboxKelompok.Text.Trim();
            kelompokDB.KategorikanK = cboxKategori.Text.Trim();
            kelompokDB.BibitEkor = txtBibitEkor.Text.Trim();
            kelompokDB.BibitKG = txtBibitKG.Text.Trim();
            kelompokDB.SiklusBulan = txtPeriode.Text.Trim();
            kelompokDB.SiklusAwal = txtAwal.Text.Trim();
            kelompokDB.SiklusAkhir = txtAkhir.Text.Trim();
            kelompokDB.PresenMati = txtKematian.Text.Trim();
            kelompokDB.PresenProduktif = txtProduktif.Text.Trim();
            using (BIDBEntities DB = new BIDBEntities())
            {
                if (kelompokDB.KelompokID == 0)//Insert
                    DB.Table_Kelompok2.Add(kelompokDB);
                else //Update 
                    DB.Entry(kelompokDB).State = EntityState.Modified;
                DB.SaveChanges();
            }
            Clear();
            PopulateDataGridView();
            MessageBox.Show("Berhasil Tersimpan");
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Apakah Anda Yakin Ingin Menghapus Item Ini ?", "Perhatian", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (BIDBEntities DB = new BIDBEntities())
                {
                    var entry = DB.Entry(kelompokDB);
                    if (entry.State == EntityState.Detached)
                        DB.Table_Kelompok2.Attach(kelompokDB);
                    DB.Table_Kelompok2.Remove(kelompokDB);
                    DB.SaveChanges();
                    PopulateDataGridView();
                    Clear();
                    MessageBox.Show("Berhasil Terhapus");
                }

            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Application.Workbooks.Add(Type.Missing);

            for (int i = 1; i < dgvKelompok.Columns.Count + 1; i++)
            {
                excel.Cells[1, i] = dgvKelompok.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < dgvKelompok.Rows.Count; i++)
            {
                for (int j = 0; j < dgvKelompok.Columns.Count; j++)
                {
                    excel.Cells[i + 2, j + 1] = dgvKelompok.Rows[i].Cells[j].Value?.ToString();
                }
            }
            excel.Visible = true;
        }
    }
}
