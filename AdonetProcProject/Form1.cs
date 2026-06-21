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
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-74G97I3\\SQLEXPRESS;Database=SoftMagaza;Integrated Security=true");

        public void Listele()
        {
            SqlCommand command = new SqlCommand();
            command.Connection = con;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "MListele";
            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand command = new SqlCommand();
            command.Connection = con;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "MusteriEkle";

            command.Parameters.AddWithValue("AdSoyad",textBox1.Text);
            command.Parameters.AddWithValue("Yas",textBox2.Text);
            command.Parameters.AddWithValue("Maas",textBox3.Text);
            command.Parameters.AddWithValue("Ciro",textBox4.Text);
            command.Parameters.AddWithValue("Bakiye",textBox5.Text);

            command.ExecuteNonQuery();
            con.Close();
            Listele();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand command = new SqlCommand();
            command.Connection = con;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "MusteriYenile";

            command.Parameters.AddWithValue("MusteriNo", textBox1.Tag);
            command.Parameters.AddWithValue("AdSoyad", textBox1.Text);
            command.Parameters.AddWithValue("Yas", textBox2.Text);
            command.Parameters.AddWithValue("Maas", textBox3.Text);
            command.Parameters.AddWithValue("Ciro", textBox4.Text);
            command.Parameters.AddWithValue("Bakiye", textBox5.Text);

            command.ExecuteNonQuery();
            con.Close();

            Listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "MSil";
            cmd.Parameters.AddWithValue("MusteriNo", textBox1.Tag);
            cmd.ExecuteNonQuery();
            con.Close();
            Listele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //    int satir = dataGridView1.SelectedCells[0].RowIndex;
            //    textBox1.Tag = dataGridView1.Rows[satir].Cells[0].Value.ToString();
            //    textBox1.Text = dataGridView1.Rows[satir].Cells[1].Value.ToString();
            //    textBox2.Text = dataGridView1.Rows[satir].Cells[2].Value.ToString();
            //    textBox3.Text = dataGridView1.Rows[satir].Cells[3].Value.ToString();
            //    textBox4.Text = dataGridView1.Rows[satir].Cells[4].Value.ToString();
            //    textBox5.Text = dataGridView1.Rows[satir].Cells[5].Value.ToString();

            textBox1.Tag = dataGridView1.CurrentRow.Cells["MusteriNo"].Value;
            textBox1.Text = dataGridView1.CurrentRow.Cells["AdSoyad"].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells["Yas"].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells["Maas"].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells["Ciro"].Value.ToString();
            textBox5.Text = dataGridView1.CurrentRow.Cells["Bakiye"].Value.ToString();
        }
    }
}
