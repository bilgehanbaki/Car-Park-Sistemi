using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {// Şifreni Pwd kısmına yazdım, tırnak işaretlerini unutma
        string baglantiYolu = "Server=localhost;Database=GumrukOtomasyon;Uid=root;Pwd=123bilge;";
        public Form1 form1;

        public Form2(string plaka, Form1 form1)
        {
            InitializeComponent();

            plakatxtbox.Text = plaka;
            this.form1 = form1;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection baglanti = new MySqlConnection(baglantiYolu))
                {
                    baglanti.Open();

                    // 4. ve 6. maddeye göre SQL sorgusu
                    string sorgu = "INSERT INTO TescilIslemleri (sofor_ad, sofor_soyad, baba_adi, tc_no, pasaport_no, arac_turu, arac_markasi, arac_modeli, model_yili, yuk_durumu, yuk_bilgisi) " +
                                   "VALUES (@ad, @soyad, @baba, @tc, @pas, @turu, @marka, @model, @yil, @durum, @bilgi)";

                    MySqlCommand komut = new MySqlCommand(sorgu, baglanti);

                    // Formundaki araçların (Name) özelliklerini kontrol etmeyi unutma!
                    komut.Parameters.AddWithValue("@ad", textBox1.Text);
                    komut.Parameters.AddWithValue("@soyad", textBox2.Text);
                    komut.Parameters.AddWithValue("@baba", textBox3.Text);
                    komut.Parameters.AddWithValue("@tc", textBox4.Text);
                    komut.Parameters.AddWithValue("@pas", textBox5.Text);
                    komut.Parameters.AddWithValue("@turu", comboBox1.Text);
                    komut.Parameters.AddWithValue("@marka", comboBox2.Text);
                    komut.Parameters.AddWithValue("@model", textBox7.Text); // Araç Modeli
                    komut.Parameters.AddWithValue("@yil", numericUpDown1.Value);
                    komut.Parameters.AddWithValue("@durum", comboBox3.Text); // Yeni eklediğin Yük Durumu
                    komut.Parameters.AddWithValue("@bilgi", textBox7.Text); // Yük Bilgisi

                    komut.ExecuteNonQuery();
                    DialogResult sonuc = MessageBox.Show("İşlem Başarılı! Kayıt veritabanına eklendi.");
                    if (sonuc == DialogResult.OK)
                    {
                        this.Hide();
                        form1.Show();
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bir hata oluştu: " + hata.Message);
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            // Form 2'deki kayıt başarılı olduktan sonra eklenecek kısım
            Form3 f3 = new Form3();
            f3.Show();
            this.Hide(); // Form 2'yi gizler
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}