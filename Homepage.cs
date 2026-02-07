using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Budidaya_Ikan_dotnet;

namespace Budidaya_Ikan
{
    public partial class Homepage : Form
    {
        public Homepage()
        {
            InitializeComponent();
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            Setup setupPage = new Setup();
            setupPage.Show();
            this.Hide();
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            Transaksi transaksiPage = new Transaksi();
            // Menampilkan halaman Kelompok
            transaksiPage.Show();
            // (Opsional) Menyembunyikan halaman Setup saat pindah ke kelompokPage
            this.Hide();
        }

        private void btnKelompok_Click(object sender, EventArgs e)
        {
            Kelompok kelompokPage = new Kelompok();
            kelompokPage.Show();
            this.Hide();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            Laporan laporanPage = new Laporan();
            laporanPage.Show();
            this.Hide();
        }

        private void btnTransaksi_Click_1(object sender, EventArgs e)
        {
            Transaksi transaksiPage = new Transaksi();
            // Menampilkan halaman Kelompok
            transaksiPage.Show();
            // (Opsional) Menyembunyikan halaman Setup saat pindah ke kelompokPage
            this.Hide();
        }

        private void btnKelompok_Click_1(object sender, EventArgs e)
        {
            Kelompok kelompokPage = new Kelompok();
            kelompokPage.Show();
            this.Hide();
        }

        private void btnLaporan_Click_1(object sender, EventArgs e)
        {
            Laporan laporanPage = new Laporan();
            laporanPage.Show();
            this.Hide();
        }
    }
}
