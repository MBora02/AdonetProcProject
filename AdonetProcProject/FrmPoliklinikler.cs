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
    public partial class FrmPoliklinikler : Form
    {
        // SQL bağlantısı (Hastane otomasyon - poliklinik işlemleri)
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Database=HospitalAutomation;Integrated Security=true");
        // POLİKLİNİK LİSTELEME (Stored Procedure: PListele)
        public void Listele()
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PListele";
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dr = new DataTable();
            adapter.Fill(dr);
            dataGridView1.DataSource = dr;

        }
        public FrmPoliklinikler()
        {
            InitializeComponent();
        }
        // BUTON 1 - LİSTELEME
        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            Listele();
        }
        // BUTON 2 - POLİKLİNİK EKLEME (Stored Procedure: PEkle)
        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PEkle";

            cmd.Parameters.AddWithValue("PoliklinikAd", textBox1.Text);
            cmd.Parameters.AddWithValue("KatNo", textBox2.Text);
            cmd.Parameters.AddWithValue("OdaSayisi", textBox3.Text);
            cmd.Parameters.AddWithValue("DoktorSayisi", textBox4.Text);

            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
        }
        // BUTON 3 - POLİKLİNİK SİLME (Stored Procedure: PSil)
        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PSil";
            cmd.Parameters.AddWithValue("PoliklinikID", textBox1.Tag);
            cmd.ExecuteNonQuery();
            con.Close();
            Listele();

        }
        // BUTON 4 - POLİKLİNİK GÜNCELLEME (Stored Procedure: PGuncelle)
        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PGuncelle";
            cmd.Parameters.AddWithValue("PoliklinikID", textBox1.Tag);
            cmd.Parameters.AddWithValue("PoliklinikAd", textBox1.Text);
            cmd.Parameters.AddWithValue("KatNo", textBox2.Text);
            cmd.Parameters.AddWithValue("OdaSayisi", textBox3.Text);
            cmd.Parameters.AddWithValue("DoktorSayisi", textBox4.Text);

            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
        }
        // FORM LOAD
        // Grid başlangıçta gizlenir
        private void FrmPoliklinikler_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible= false;
        }
        // GRID SATIR SEÇME
        // Seçilen poliklinik bilgilerini textboxlara aktarır
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridView1.SelectedCells[0].RowIndex;
            textBox1.Tag = dataGridView1.Rows[satir].Cells[0].Value.ToString();
            textBox1.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.Rows[satir].Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.Rows[satir].Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.Rows[satir].Cells[4].Value.ToString();
        }
        // MENÜ - DOKTORLAR FORMU
        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDoktorlar frmDoktorlar= new FrmDoktorlar();
            frmDoktorlar.Show();
            this.Hide();
        }
        // MENÜ - HASTALAR FORMU
        private void hastalarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHastalar frmHastalar= new FrmHastalar();
            frmHastalar.Show();
            this.Hide();
        }
        // BUTON 5 - POLİKLİNİK ARAMA (Stored Procedure: PPoliklinikAra)
        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "PPoliklinikAra";

            cmd.Parameters.AddWithValue("@PoliklinikAd", textBox1.Text);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }
        // MENÜ - RAPOR FORMU
        private void raporToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRapor frmRapor=new FrmRapor();
            frmRapor.Show();
            this.Hide();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
