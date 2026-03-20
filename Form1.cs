using Microsoft.Data.SqlClient;
using System.Data;

namespace Gezondsheidonderzoek
{
    public partial class Form1 : Form
    {

        private void LoadData()
        {
            string connectionString = @"Data Source=PIETER;Initial Catalog=Gezondheidsonderzoek;Trusted_Connection=Yes;TrustServerCertificate=true";

            string query = "SELECT * FROM dbo.Gezond";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();

                adapter.Fill(table);

                dataGridView1.DataSource = table;
            }
        }

        private void SendData()
        {
            string connectionString = @"Data Source=PIETER;Initial Catalog=Gezondheidsonderzoek;Trusted_Connection=Yes;TrustServerCertificate=true";

            string query = "INSERT INTO dbo.Gezond (naam) VALUES (@naam)";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@naam", textBox1.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
            MessageBox.Show("Data toegevoegd");
        }

        private void DeleteData()
        {
            string connectionString = @"Data Source=PIETER;Initial Catalog=Gezondheidsonderzoek;Trusted_Connection=Yes;TrustServerCertificate=true";
            string query = "DELETE FROM dbo.Gezond";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadData();
            MessageBox.Show("Data verwijderd");
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SendData();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Verwijder_btn_Click(object sender, EventArgs e)
        {
            DeleteData();
        }
    }
}
