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
    public partial class FrmKayit : Form
    {
        // SQL bağlantısı (Hastane otomasyon kayıt sistemi)
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Database=HospitalAutomation;Integrated Security=true");

        public FrmKayit()
        {
            InitializeComponent();
        }
        // BUTON 1 - KAYIT OL (Stored Procedure: KKayit)
        // Kullanıcı kayıt işlemini gerçekleştirir
        private void button1_Click(object sender, EventArgs e)
        {
            con.Open(); 
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "KKayit"; 

            // Parametreleri ekleyelim
            cmd.Parameters.AddWithValue("@AdSoyad", textBox1.Text);
            cmd.Parameters.AddWithValue("@KullaniciAdi", textBox2.Text);
            cmd.Parameters.AddWithValue("@Sifre", textBox3.Text);
            cmd.Parameters.AddWithValue("@Mail", textBox4.Text);
            cmd.Parameters.AddWithValue("@Telefon", textBox5.Text);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Kayıt Başarılı!");

            FrmPoliklinikler frmPoliklinikler = new FrmPoliklinikler();
            frmPoliklinikler.Show();
            this.Hide();
        }
        // BUTON 2 - GİRİŞ FORMUNA DÖN
        private void button2_Click(object sender, EventArgs e)
        {
            FrmGiris frmGiris= new FrmGiris();
            frmGiris.Show();
            this.Hide();
        }

        private void FrmKayit_Load(object sender, EventArgs e)
        {

        }
    }
}
