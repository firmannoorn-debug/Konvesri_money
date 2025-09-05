namespace Konversi_Money
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

            cmbinput.Items.AddRange(new string[] { "IDR", "USD", "EUR" });
            cmboutput.Items.AddRange(new string[] { "IDR", "USD", "EUR" });

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmdbox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnconvert_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtbox.Text, out double jumlah))
            {
                MessageBox.Show("Masukkan angka yang valid!");
                return;
            }

            string dari = (cmbinput.SelectedItem != null) ? cmbinput.SelectedItem.ToString() : null;
            string ke = (cmboutput.SelectedItem != null) ? cmboutput.SelectedItem.ToString() : null; // Ganti cmbbox dengan cmboutput

            if (string.IsNullOrEmpty(dari) || string.IsNullOrEmpty(ke))
            {
                MessageBox.Show("Pilih mata uang dulu!");
                return;
            }

            double hasil = KonversiMataUang(jumlah, dari, ke);
            txthasil.Text = hasil.ToString("N2");
        }

        private double KonversiMataUang(double jumlah, string dari, string ke)
        {
            const double usdToIdr = 15000;
            const double eurToIdr = 16000;
            const double eurToUsd = eurToIdr / usdToIdr; // Nilai tukar EUR ke USD

            // Konversi ke IDR terlebih dahulu
            double dalamIDR = 0;
            switch (dari)
            {
                case "USD": dalamIDR = jumlah * usdToIdr; break;
                case "EUR": dalamIDR = jumlah * eurToIdr; break;
                default: dalamIDR = jumlah; break; // IDR
            }

            // Konversi dari IDR ke mata uang tujuan
            switch (ke)
            {
                case "USD": return dalamIDR / usdToIdr;
                case "EUR": return dalamIDR / eurToIdr;
                default: return dalamIDR; // IDR
            }
        }


        private void txthasil_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
