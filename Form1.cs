using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Media;
using System.Windows.Forms.DataVisualization.Charting;

namespace Gezondsheidonderzoek
{
    public partial class Form1 : Form
    {
        int aantalFruitPerDag;
        int sportPerWeek;
        private SoundPlayer player;

        Chart chartFruit;
        Chart chartSport;

        Chart chartFruit1;

        private string connectionString = @"Data Source=PIETER;Initial Catalog=Gezondheidsonderzoek;Trusted_Connection=Yes;TrustServerCertificate=true";

        void Excel()
        {
            var data = new List<Gezond>();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT naam, aantal_fruit_per_dag, aantal_sport_per_week FROM dbo.gezond";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        data.Add(new Gezond
                        {
                            Naam = reader["naam"].ToString(),
                            AantalFruitPerDag = Convert.ToInt32(reader["aantal_fruit_per_dag"]),
                            AantalSportPerWeek = Convert.ToInt32(reader["aantal_sport_per_week"])
                        });
                    }
                }
            }

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Gezond");

                ws.Cell(1, 1).Value = "Naam";
                ws.Cell(1, 2).Value = "Aantal fruit per dag";
                ws.Cell(1, 3).Value = "Aantal sport per week";

                for (int i = 0; i < data.Count; i++)
                {
                    ws.Cell(i + 2, 1).Value = data[i].Naam;
                    ws.Cell(i + 2, 2).Value = data[i].AantalFruitPerDag;
                    ws.Cell(i + 2, 3).Value = data[i].AantalSportPerWeek;
                }

                ws.Range(1, 1, 1, 3).Style.Font.Bold = true;
                ws.Columns().AdjustToContents();


                var dialog = new SaveFileDialog
                {
                    Title = "Save Excel File",
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = "gezond_export.xlsx"
                };

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var filePath = dialog.FileName;

                    workbook.SaveAs(filePath);
                }
            }
        }

        void LoadCharts()
        {
            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Vertical;

            chartFruit = new Chart();
            chartSport = new Chart();

            chartFruit1 = new Chart();

            chartFruit.Dock = DockStyle.Fill;
            chartSport.Dock = DockStyle.Fill;

            chartFruit1.Dock = DockStyle.Fill;

            chartFruit.ChartAreas.Add(new ChartArea());
            chartSport.ChartAreas.Add(new ChartArea());

            chartFruit1.ChartAreas.Add(new ChartArea());

            tabPage5.Controls.Add(chartFruit1);

            split.Panel1.Controls.Add(chartFruit);
            split.Panel2.Controls.Add(chartSport);

            tabPage3.Controls.Clear();
            tabPage3.Controls.Add(split);
        }

        private void LoadData()
        {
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
            sportPerWeek = comboBox1.Text switch
            {
                "niet" => 0,
                "1 keer" => 1,
                "2 keer" => 2,
                "3 keer" => 3,
                "meer dan 3" => 4,
                _ => 0
            };

            string query = "INSERT INTO dbo.Gezond (naam, aantal_fruit_per_dag, aantal_sport_per_week) VALUES (@naam, @aantalfruitperdag, @aantalsportperweek)";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@naam", textBox1.Text);
                    cmd.Parameters.AddWithValue("@aantalfruitperdag", aantalFruitPerDag);
                    cmd.Parameters.AddWithValue("@aantalsportperweek", sportPerWeek);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
            MessageBox.Show("Data toegevoegd");
        }

        private void DeleteData()
        {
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
            LoadData();
            LoadCharts();
            player = new SoundPlayer(Properties.Resources.skebob);

            resizeImage.Image = Properties.Resources.goat;
            resizeImage.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SendData();
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            aantalFruitPerDag = 0;
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {
            aantalFruitPerDag = 1;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            aantalFruitPerDag = 3;
        }

        private void Verwijder_btn_Click(object sender, EventArgs e)
        {
            DeleteData();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            aantalFruitPerDag = 2;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            aantalFruitPerDag = 4;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BackColor = Color.Red;
            const string message = "Weet je het zeker?";
            const string caption = "Form sluiten";
            var result = MessageBox.Show(message, caption,
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
            LoadData();
            ophalenCijfersUitDatabase();
        }

        private void Form1_ResizeBegin(object sender, EventArgs e)
        {
            resizeImage.BringToFront();
            resizeImage.Visible = true;

            player.PlayLooping();
        }

        void ophalenCijfersUitDatabase()
        {

            int totAantal = 0;
            int totAantalFruit = 0;
            int totAantalSporten = 0;

            using (SqlConnection cnn = new SqlConnection(connectionString))
            {
                cnn.Open();

                // totaal deelnemers
                string sql = "SELECT COUNT(*) FROM dbo.Gezond";
                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                {
                    totAantal = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // fruit totaal
                sql = "SELECT ISNULL(SUM(aantal_fruit_per_dag), 0) FROM dbo.Gezond";
                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                {
                    totAantalFruit = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // sport totaal
                sql = "SELECT ISNULL(SUM(aantal_sport_per_week), 0) FROM dbo.Gezond";
                using (SqlCommand cmd = new SqlCommand(sql, cnn))
                {
                    totAantalSporten = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            chartFruit1.Series.Clear();

            Series fruit1Series = new Series("Fruit1");
            fruit1Series.ChartType = SeriesChartType.Column;
            chartFruit1.Series.Add(fruit1Series);
            fruit1Series.Points.AddXY("Fruit", totAantalFruit);
            fruit1Series.Points.AddXY("Geen fruit", Math.Max(1, totAantal - totAantalFruit));

            chartFruit.Series.Clear();
            chartFruit.Titles.Clear();

            Series fruitSeries = new Series("Fruit");
            fruitSeries.ChartType = SeriesChartType.Pie;

            fruitSeries.Points.AddXY("Fruit", totAantalFruit);
            fruitSeries.Points.AddXY("Geen fruit", Math.Max(1, totAantal - totAantalFruit));

            chartFruit.Series.Add(fruitSeries);
            chartFruit.Titles.Add("Fruit consumptie");
            chartFruit.Invalidate();

            chartSport.Series.Clear();
            chartSport.Titles.Clear();

            Series sportSeries = new Series("Sport");
            sportSeries.ChartType = SeriesChartType.Pie;

            sportSeries.Points.AddXY("Sport", totAantalSporten);
            sportSeries.Points.AddXY("Geen sport", Math.Max(1, totAantal - totAantalSporten));

            chartSport.Series.Add(sportSeries);
            chartSport.Titles.Add("Sport activiteiten");
            chartSport.Invalidate();
        }

        private void exportBtn_Click(object sender, EventArgs e)
        {
            Excel();
        }
    }
    public class Gezond
    {
        public string Naam { get; set; }
        public int AantalFruitPerDag { get; set; }
        public int AantalSportPerWeek { get; set; }
    }
}
