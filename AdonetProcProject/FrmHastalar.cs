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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AdonetProcProject
{
    public partial class FrmHastalar : Form
    {
        // SQL bağlantısı (Hastane otomasyon hasta işlemleri)
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Database=HospitalAutomation;Integrated Security=true");
        // HASTA LİSTELEME (Stored Procedure: HList)
        // Tüm hastaları DataGridView'e getirir
        public void Listele()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "HList";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dr = new DataTable();
            adapter.Fill(dr);
            dataGridView1.DataSource = dr;

        }
        // DOKTOR COMBOBOX DOLDURMA (Stored Procedure: DComboListele)
        // Hastaya doktor seçimi için liste oluşturur
        public void DoktorDoldur()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DComboListele"; 

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "AdSoyad";
            comboBox1.ValueMember = "DoktorID";
        }
        public FrmHastalar()
        {
            InitializeComponent();
        }
        // GRID SATIR SEÇİMİ
        // Seçilen hasta bilgilerini form alanlarına doldurur
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridView1.SelectedCells[0].RowIndex;
            textBox1.Tag = dataGridView1.Rows[satir].Cells[0].Value.ToString();
            textBox1.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.Rows[satir].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.Rows[satir].Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.Rows[satir].Cells[4].Value.ToString();
            textBox5.Text = dataGridView1.Rows[satir].Cells[5].Value.ToString();
            textBox6.Text = dataGridView1.Rows[satir].Cells[6].Value.ToString();
            dateTimePicker1.Text = dataGridView1.Rows[satir].Cells[7].Value.ToString();
            comboBox1.SelectedValue = dataGridView1.Rows[satir].Cells[8].Value;
        }
        // FORM LOAD
        // Grid gizlenir ve doktor listesi combobox'a yüklenir
        private void FrmHastalar_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            DoktorDoldur();
        }
        // MENÜ - POLİKLİNİKLER FORMUNA GEÇİŞ
        private void polikliniklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliklinikler frmPoliklinikler = new FrmPoliklinikler();
            frmPoliklinikler.Show();
            this.Hide();
        }
        // MENÜ - DOKTORLAR FORMUNA GEÇİŞ
        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDoktorlar frmDoktorlar = new FrmDoktorlar();
            frmDoktorlar.Show();
            this.Hide();
        }
        // BUTON 1 - HASTALARI LİSTELEME
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            Listele();
        }
        // BUTON 3 - HASTA SİLME (Stored Procedure: HSil)
        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "HSil";
            cmd.Parameters.AddWithValue("HastaID", textBox1.Tag);
            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
        }
        // BUTON 2 - HASTA EKLEME (Stored Procedure: HEkle)
        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("HEkle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@AdSoyad", textBox1.Text);
            cmd.Parameters.AddWithValue("@TcNo", textBox2.Text);
            cmd.Parameters.AddWithValue("@Yas", textBox3.Text);
            cmd.Parameters.AddWithValue("@Kilo", textBox4.Text);
            cmd.Parameters.AddWithValue("@Boy", textBox5.Text);
            cmd.Parameters.AddWithValue("@ReceteBigisi", textBox6.Text); // Prosedürdeki isme dikkat
            cmd.Parameters.AddWithValue("@RandevuTarihi", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@DoktorID", comboBox1.SelectedValue);

            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
            MessageBox.Show("Hasta başarıyla kaydedildi.");
        }
        // BUTON 4 - HASTA GÜNCELLEME (Stored Procedure: HGuncelle)
        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("HGuncelle", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@HastaID", textBox1.Tag); // Seçili olan hastanın ID'si
            cmd.Parameters.AddWithValue("@AdSoyad", textBox1.Text);
            cmd.Parameters.AddWithValue("@TcNo", textBox2.Text);
            cmd.Parameters.AddWithValue("@Yas", textBox3.Text);
            cmd.Parameters.AddWithValue("@Kilo", textBox4.Text);
            cmd.Parameters.AddWithValue("@Boy", textBox5.Text);
            cmd.Parameters.AddWithValue("@ReceteBilgisi", textBox6.Text);
            cmd.Parameters.AddWithValue("@RandevuTarihi", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@DoktorID", comboBox1.SelectedValue);

            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
            MessageBox.Show("Hasta bilgileri güncellendi.");
        }
        // BUTON 5 - HASTA ARAMA (Stored Procedure: HHastaAra)
        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "HHastaAra";

            cmd.Parameters.AddWithValue("@AdSoyad", textBox1.Text);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridView1.Visible = true;
            dataGridView1.DataSource = dt;
            con.Close();
        }
        // MENÜ - RAPOR FORMUNA GEÇİŞ
        private void raporToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRapor frmRapor = new FrmRapor();
            frmRapor.Show();
            this.Hide();
        }
    }
}
