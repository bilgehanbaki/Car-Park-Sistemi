using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void btnXraySevk_Click(object sender, EventArgs e)
        {
            try
            {
                string baglantiYolu = "Server=localhost;Database=GumrukOtomasyon;Uid=root;Pwd=;";
                using (MySqlConnection baglanti = new MySqlConnection(baglantiYolu))
                {
                    baglanti.Open();
                    // ComboBox isimlerini kendi tasarımındaki isimlerle (Örn: cmbSevkNedenleri) kontrol et
                    string sorgu = "INSERT INTO XrayIslemleri (plaka, sevk_nedeni) VALUES (@plaka, @neden)";
                    MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                    komut.Parameters.AddWithValue("@plaka", comboBox1.Text);
                    komut.Parameters.AddWithValue("@neden", comboBox2.Text);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Araç X-Ray sevk listesine başarıyla eklendi.");
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

