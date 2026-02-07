using System;
using System.Reflection;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // GÝRÝÞ BUTONU (Senin formundaki 'giriþ' yazan buton)
        private void button1_Click(object sender, EventArgs e)
        {
            string cekiciPlaka = textBox1.Text.ToUpper();
            string dorsePlaka = textBox2.Text.ToUpper();
            string kayitZamani = DateTime.Now.ToString("dd.MM.yyyy HH:mm"); // Madde 6

            if (!string.IsNullOrWhiteSpace(cekiciPlaka))
            {
                // Madde 3 ve 6'ya uygun kayýt
                string yeniKayit = $"[GÝRÝÞ] Çekici: {cekiciPlaka} | Dorse: {dorsePlaka} | Saat: {kayitZamani}";
                listBox1.Items.Add(yeniKayit);

                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
            }
            else
            {
                MessageBox.Show("Lütfen çekici plakasýný girin!");
            }
        }

        // ÇIKIÞ BUTONU (Senin formundaki 'çýkýþ' yazan buton)
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                int index = listBox1.SelectedIndex;
                string seciliKayit = listBox1.SelectedItem.ToString();
                string cikisSaati = DateTime.Now.ToString("HH:mm");

                listBox1.Items[index] = seciliKayit + " -- ÇIKIÞ YAPILDI: " + cikisSaati;
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir araç seçin!");
            }
        }

        // Çýkýþ Butonu (button3)
        private void button3_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedIndex != -1)
            {
                Form2 frm2 = new Form2(listBox1.SelectedItem?.ToString(), this);
                frm2.Show();


                //string seciliKayit = listBox1.SelectedItem.ToString();
                //string cikisSaati = DateTime.Now.ToString("HH:mm");

                //int index = listBox1.SelectedIndex;
                //// Seçili satýrý güncelle: Mevcut yazý + Çýkýþ saati
                //listBox1.Items[index] = seciliKayit + " -- Çýkýþ: " + cikisSaati;
            }
            else
            {
                MessageBox.Show("Lütfen önce listeden bir plaka seçin!");
            }
            // if(listBox1.SelectedIndex != -1)
            //{
            //    string seciliKayit = listBox1.SelectedItem.ToString();
            //    string cikisSaati = DateTime.Now.ToString("HH:mm");

            //    int index = listBox1.SelectedIndex;
            //    listBox1.Items[index] = seciliKayit + " -- Çýkýþ: " + cikisSaati;
            //}
            //else
            //{
            //    MessageBox.Show("Lütfen önce çýkýþ yapacak aracý listeden seçin!");
            //}
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}