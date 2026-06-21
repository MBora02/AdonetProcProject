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
    public partial class FrmDoktorlar : Form
    {
        // SQL Server bağlantısı (Stored Procedure kullanılan hastane sistemi)
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Database=HospitalAutomation;Integrated Security=true");
        // DOKTOR LİSTELEME (Stored Procedure: DList)
        // Tüm doktorları DataGridView'e getirir
        public void Listele()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DList";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dr = new DataTable();
            adapter.Fill(dr);
            dataGridView1.DataSource = dr;

        }
        // POLİKLİNİK COMBOBOX DOLDURMA (Stored Procedure: PComboListele)
        // ComboBox'a poliklinikleri getirir
        public void PoliklinikDoldur()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PComboListele"; 

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "PoliklinikAd"; 
            comboBox1.ValueMember = "PoliklinikID";   
        }
        public FrmDoktorlar()
        {
            InitializeComponent();
        }
        // GRID SATIR SEÇİMİ
        // Seçilen doktor bilgilerini form alanlarına doldurur
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridView1.SelectedCells[0].RowIndex;
            textBox1.Tag = dataGridView1.Rows[satir].Cells[0].Value.ToString();
            textBox1.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.Rows[satir].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.Rows[satir].Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.Rows[satir].Cells[4].Value.ToString();
            comboBox1.SelectedValue = dataGridView1.Rows[satir].Cells[5].Value.ToString();
        }
        // FORM LOAD
        // Grid gizlenir, poliklinikler combobox doldurulur
        private void FrmDoktorlar_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            PoliklinikDoldur();
        }
        // BUTON 1 - DOKTORLARI LİSTELEME
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            Listele();
        }
        // BUTON 2 - DOKTOR EKLEME (Stored Procedure: DEkle)
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DEkle"; 
            
            cmd.Parameters.AddWithValue("@AdSoyad", textBox1.Text);
            cmd.Parameters.AddWithValue("@UzmanlikAlani", textBox2.Text);
            cmd.Parameters.AddWithValue("@Yas", int.Parse(textBox3.Text)); 
            cmd.Parameters.AddWithValue("@DiplomaNo", int.Parse(textBox4.Text)); 
            cmd.Parameters.AddWithValue("@PoliklinikID", comboBox1.SelectedValue); 

            cmd.ExecuteNonQuery();

            con.Close();
            Listele(); 

            MessageBox.Show("Doktor başarıyla eklendi.");
        }
        // BUTON 3 - DOKTOR SİLME (Stored Procedure: DSil)
        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DSil";
            cmd.Parameters.AddWithValue("DoktorID", textBox1.Tag);
            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
        }
        // BUTON 4 - DOKTOR GÜNCELLEME (Stored Procedure: DGuncelle)
        private void button4_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DGuncelle";

            cmd.Parameters.AddWithValue("DoktorID", textBox1.Tag);
            cmd.Parameters.AddWithValue("AdSoyad", textBox1.Text);
            cmd.Parameters.AddWithValue("UzmanlikAlani", textBox2.Text);
            cmd.Parameters.AddWithValue("Yas", textBox3.Text);
            cmd.Parameters.AddWithValue("DiplomaNo", textBox4.Text);
            cmd.Parameters.AddWithValue("PoliklinikID", comboBox1.SelectedValue);

            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
            MessageBox.Show("Güncelleme işlemi başarılı.");
        }
        // MENÜ - POLİKLİNİKLER FORMUNA GEÇİŞ
        private void polikliniklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliklinikler frmPoliklinikler = new FrmPoliklinikler();
            frmPoliklinikler.Show();
            this.Hide();
        }
        // MENÜ - HASTALAR FORMUNA GEÇİŞ
        private void hastalarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHastalar frmHastalar = new FrmHastalar();
            frmHastalar.Show();
            this.Hide();
        }
        // BUTON 5 - DOKTOR ARAMA (Stored Procedure: DDoktorAra)
        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "DDoktorAra";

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

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
