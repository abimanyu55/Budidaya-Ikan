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
    public partial class Transaksi : Form
    {
        Table_Transaksi3 transaksiDB = new Table_Transaksi3();

        public Transaksi()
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
            //no need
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

        private void btnTransaksi_Click_1(object sender, EventArgs e)
        {
            //no need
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

        private void Transaksi_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'bIDBDataSet1.Table_Setup3' table. You can move, or remove it, as needed.
            this.table_Setup3TableAdapter.Fill(this.bIDBDataSet1.Table_Setup3);
            Clear();
            PopulateDataGridView();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        void Clear()
        {
            txtBarang.Text = cboxIkan.Text = txtHarga.Text = txtStok.Text = txtManufaktur.Text = "";
            btnAdd.Text = "Save";
            btnDelete.Enabled = false;
            transaksiDB.TransaksiID = 0;
        }
        void PopulateDataGridView()
        {
            dgvTransaksi.AutoGenerateColumns = false;
            using (BIDBEntities DB = new BIDBEntities())
            {
                dgvTransaksi.DataSource = DB.Table_Transaksi3.ToList<Table_Transaksi3>();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            transaksiDB.Barang = txtBarang.Text.Trim();
            transaksiDB.HargaTR = txtHarga.Text.Trim();
            transaksiDB.KaegoriIkanT = cboxIkan.Text.Trim();
            transaksiDB.Stok = txtStok.Text.Trim();
            transaksiDB.Manufaktur = txtManufaktur.Text.Trim();
            using (BIDBEntities DB = new BIDBEntities())
            {
                if (transaksiDB.TransaksiID == 0)//Insert
                    DB.Table_Transaksi3.Add(transaksiDB);
                else //Update
                    DB.Entry(transaksiDB).State = EntityState.Modified;
                DB.SaveChanges();
            }
            Clear();
            PopulateDataGridView();
            MessageBox.Show("Berhasil Tersimpan");

        }

        private void dgvTransaksi_DoubleClick(object sender, EventArgs e)
        {
            if (dgvTransaksi.CurrentRow.Index != -1)
            {
                transaksiDB.TransaksiID = Convert.ToInt32(dgvTransaksi.CurrentRow.Cells["TransaksiID"].Value);
                using (BIDBEntities DB = new BIDBEntities())
                {
                    transaksiDB = DB.Table_Transaksi3.Where(x => x.TransaksiID == transaksiDB.TransaksiID).FirstOrDefault();
                    txtBarang.Text = transaksiDB.Barang;
                    cboxIkan.Text = transaksiDB.KaegoriIkanT;
                    txtHarga.Text = transaksiDB.HargaTR;
                    txtStok.Text = transaksiDB.Stok;
                    txtManufaktur.Text = transaksiDB.Manufaktur;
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
                    var entry = DB.Entry(transaksiDB);
                    if (entry.State == EntityState.Detached)
                        DB.Table_Transaksi3.Attach(transaksiDB);
                    DB.Table_Transaksi3.Remove(transaksiDB);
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

            for (int i = 1; i < dgvTransaksi.Columns.Count + 1; i++)
            {
                excel.Cells[1, i] = dgvTransaksi.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < dgvTransaksi.Rows.Count; i++)
            {
                for (int j = 0; j < dgvTransaksi.Columns.Count; j++)
                {
                    excel.Cells[i + 2, j + 1] = dgvTransaksi.Rows[i].Cells[j].Value?.ToString();
                }
            }
            excel.Visible = true;
        }
    }
}
