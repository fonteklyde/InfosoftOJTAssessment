using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InfosoftOJTAssessment
{
    public partial class EditVideoForm : Form
    {
        private int videoId;
        public EditVideoForm(int id, string title, string category, int maxDays, int quantity)
        {
            InitializeComponent();

            videoId = id;
            txtTitle.Text = title;
            cmbCategory.Text = category;
            numMaxDays.Value = maxDays;
            numQuantity.Value = quantity;
        }

        private void btnAddVideo_Click(object sender, EventArgs e)
        {
            decimal price = 0;

            if (cmbCategory.Text == "VCD")
                price = 25;
            else if (cmbCategory.Text == "DVD")
                price = 50;

            using(SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();

                string query = @"UPDATE Videos 
                         SET Title = @Title,
                             Category = @Category,
                            RentalPrice = @Price,
                             MaxDays = @MaxDays,
                            Quantity = @Quantity
                         WHERE VideoId = @VideoId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@VideoId", videoId);
                    cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@MaxDays", numMaxDays.Value);
                    cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Video updated successfully!");
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
