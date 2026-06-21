using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdonetProcProject
{
    public partial class FrmGiris : Form
    {
        // SQL bağlantısı (Hastane otomasyon giriş sistemi)
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Database=HospitalAutomation;Integrated Security=true");

        public FrmGiris()
        {
            InitializeComponent();
        }
        // BUTON 2 - GİRİŞ YAPMA (Stored Procedure: KGiris)
        // 1. Boş alan kontrolü yapılır
        // 2. Kullanıcı adı ve şifre SP ile kontrol edilir
        // 3. Sonuca göre giriş verilir veya reddedilir
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                return;
            }

            con.Open();

            SqlCommand komut = new SqlCommand();
            komut.Connection = con;
            komut.CommandType = CommandType.StoredProcedure;
            komut.CommandText = "KGiris"; 

            komut.Parameters.AddWithValue("@KullaniciAdi", textBox1.Text);
            komut.Parameters.AddWithValue("@Sifre", textBox2.Text);

            object sonuc = komut.ExecuteScalar();
            con.Close();

            if (sonuc != null)
            {
                MessageBox.Show("Giriş Başarılı!");

                FrmPoliklinikler frmPoliklinikler = new FrmPoliklinikler();
                frmPoliklinikler.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Böyle bir kullanıcı bulunamadı");
            }
        }
        // BUTON 1 - KAYIT FORMUNA GEÇİŞ
        private void button1_Click(object sender, EventArgs e)
        {
            FrmKayit frmKayit=new FrmKayit();
            frmKayit.Show();
            this.Hide();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {

        }
    }
}
