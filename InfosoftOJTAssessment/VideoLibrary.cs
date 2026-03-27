using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace InfosoftOJTAssessment
{
    public partial class VideoLibrary : Form
    {
        private void LoadVideos()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                string query = "SELECT VideoID, Title, Category, RentalPrice, MaxDays, Quantity FROM Videos WHERE IsDeleted = 0";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewVideos.DataSource = dt;
            }
        }
        public VideoLibrary()
        {
            InitializeComponent();
            LoadVideos();
        }

        private void VideoLibrary_Load(object sender, EventArgs e)
        {
            dataGridViewVideos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewVideos.MultiSelect = false;
            dataGridViewVideos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Size = new Size(1200, 600);
            this.MinimumSize = new Size(1200, 600);
            this.MaximumSize = new Size(1200, 600);
        }
        private void btnAddVideo_Click(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" || cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }
            decimal price = 0;

            if (cmbCategory.Text == "VCD")
                price = 25;
            else if (cmbCategory.Text == "DVD")
                price = 50;

            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                string query = @"
                    INSERT INTO Videos 
                    (Title, Category, RentalPrice, MaxDays, Quantity)
                    VALUES
                    (@Title, @Category, @Price, @MaxDays, @Quantity)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@MaxDays", numMaxDays.Value);
                    cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            MessageBox.Show("Video added successfully!");
            LoadVideos();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewVideos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a video first.");
                return;
            }

            DataGridViewRow row = dataGridViewVideos.SelectedRows[0];

            int videoId = Convert.ToInt32(row.Cells["VideoId"].Value);
            string title = row.Cells["Title"].Value.ToString();
            string category = row.Cells["Category"].Value.ToString();
            int maxDays = Convert.ToInt32(row.Cells["MaxDays"].Value);
            int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

            EditVideoForm editForm = new EditVideoForm(videoId, title, category, maxDays, quantity);
            editForm.FormClosed += (s, args) => LoadVideos(); // refresh grid after edit
            editForm.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewVideos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a video to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this video?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            int videoId = Convert.ToInt32(
                dataGridViewVideos.SelectedRows[0].Cells["VideoID"].Value);

            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();

                using (SqlCommand check = new SqlCommand(@"
                    SELECT COUNT(*) 
                    FROM Rentals 
                    WHERE VideoID = @id AND Status = 'RENTED'", con))
                {
                    check.Parameters.AddWithValue("@id", videoId);

                    int active = (int)check.ExecuteScalar();

                    if (active > 0)
                    {
                        MessageBox.Show("Cannot remove video. It is currently rented.");
                        return;
                    }
                }

                // SOFT DELETE instead of real delete
                string query = "UPDATE Videos SET IsDeleted = 1 WHERE VideoID = @VideoID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@VideoID", videoId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Video removed successfully.");

            LoadVideos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
