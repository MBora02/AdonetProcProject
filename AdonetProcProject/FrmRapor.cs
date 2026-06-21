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
    public partial class FrmRapor : Form
    {
        // SQL bağlantısı (Hastane otomasyon - rapor ekranı)

        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Database=HospitalAutomation;Integrated Security=true");
        // GENEL RAPOR ÇALIŞTIRMA METODU
        // Parametre olarak Stored Procedure adı alır
        // Gelen sonucu DataGridView'e basar
        public void Listele(string prosedurAdi)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = prosedurAdi;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }
        public FrmRapor()
        {
            InitializeComponent();
        }

        private void FrmRapor_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Listele("Rapor1");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Listele("Rapor2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Listele("Rapor3");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Listele("Rapor4");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Listele("Rapor5");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Listele("Rapor6");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Listele("RaporHastaYas");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Listele("Rapor8");
        }

        private void polikliniklerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPoliklinikler frmPoliklinikler= new FrmPoliklinikler();
            frmPoliklinikler.Show();
            this.Hide();
        }

        private void doktorlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmDoktorlar frmDoktorlar= new FrmDoktorlar();
            frmDoktorlar.Show();
            this.Hide();
        }

        private void hastalarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmHastalar frmHastalar= new FrmHastalar();
            frmHastalar.Show();
            this.Hide();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
