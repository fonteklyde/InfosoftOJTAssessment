using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InfosoftOJTAssessment
{
    public partial class RentalForm : Form
    {
        public RentalForm()
        {
            InitializeComponent();
        }
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                string query = "SELECT CustomerID, FullName FROM Customers";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "CustomerID";
                cmbCustomer.DataSource = dt;
            }
        }
        private void LoadVideos()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                string query = "SELECT VideoID, Title, MaxDays, Quantity FROM Videos WHERE Quantity > 0 AND IsDeleted = 0";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbVideo.DisplayMember = "Title";
                cmbVideo.ValueMember = "VideoID";
                cmbVideo.DataSource = dt;
            }
        }
        private void cmbVideo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVideo.SelectedValue == null) return;

            int maxDays = Convert.ToInt32(
                ((DataRowView)cmbVideo.SelectedItem)["MaxDays"]
            );

            DateTime dueDate = dtpRentDate.Value.AddDays(maxDays);
            txtDueDate.Text = dueDate.ToShortDateString();
        }
        private void btnRent_Click(object sender, EventArgs e)
        {
            int customerId = (int)cmbCustomer.SelectedValue;
            int videoId = (int)cmbVideo.SelectedValue;

            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();

                // 1. Get MaxDays
                SqlCommand cmdGet = new SqlCommand(
                    "SELECT MaxDays, Quantity FROM Videos WHERE VideoID=@id", con);
                cmdGet.Parameters.AddWithValue("@id", videoId);

                SqlDataReader reader = cmdGet.ExecuteReader();
                reader.Read();

                int maxDays = (int)reader["MaxDays"];
                int qty = (int)reader["Quantity"];
                reader.Close();

                if (qty <= 0)
                {
                    MessageBox.Show("No stock available.");
                    return;
                }

                DateTime dueDate = dtpRentDate.Value.AddDays(maxDays);

                // 2. Insert Rental
                SqlCommand insert = new SqlCommand(@"
                    INSERT INTO Rentals (CustomerID, VideoID, DateRented, DueDate, Status)
                    VALUES (@cid, @vid, @dr, @dd, 'RENTED')", con);

                insert.Parameters.AddWithValue("@cid", customerId);
                insert.Parameters.AddWithValue("@vid", videoId);
                insert.Parameters.AddWithValue("@dr", dtpRentDate.Value);
                insert.Parameters.AddWithValue("@dd", dueDate);

                insert.ExecuteNonQuery();

                // 3. Reduce stock
                SqlCommand update = new SqlCommand(@"
                    UPDATE Videos SET Quantity = Quantity - 1 WHERE VideoID=@vid", con);

                update.Parameters.AddWithValue("@vid", videoId);
                update.ExecuteNonQuery();
            }

            MessageBox.Show("Video rented successfully!");

            LoadVideos();
            LoadRentals();
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRentals.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental record.");
                return;
            }

            DataGridViewRow row = dgvRentals.SelectedRows[0];

            int rentalId = Convert.ToInt32(row.Cells["RentalID"].Value);
            string status = row.Cells["Status"].Value.ToString();

            if (status == "RETURNED")
            {
                MessageBox.Show("This rental is already returned.");
                return;
            }

            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();

                // 1. Get rental info
                SqlCommand get = new SqlCommand(@"
                    SELECT VideoID, DueDate 
                    FROM Rentals 
                    WHERE RentalID=@id", con);

                get.Parameters.AddWithValue("@id", rentalId);

                SqlDataReader r = get.ExecuteReader();

                if (!r.Read())
                {
                    MessageBox.Show("Rental not found.");
                    return;
                }

                int videoId = Convert.ToInt32(r["VideoID"]);
                DateTime dueDate = Convert.ToDateTime(r["DueDate"]);
                r.Close();

                // 2. Compute penalty
                int overdueDays = (DateTime.Now - dueDate).Days;
                int penalty = overdueDays > 0 ? overdueDays * 5 : 0;

                // 3. Update rental
                SqlCommand updateRental = new SqlCommand(@"
                    UPDATE Rentals 
                    SET Status='RETURNED', DateReturned=@dr
                    WHERE RentalID=@id", con);

                updateRental.Parameters.AddWithValue("@dr", DateTime.Now);
                updateRental.Parameters.AddWithValue("@id", rentalId);

                updateRental.ExecuteNonQuery();

                // 4. Restore stock
                SqlCommand restore = new SqlCommand(@"
                    UPDATE Videos 
                    SET Quantity = Quantity + 1 
                    WHERE VideoID=@vid", con);

                restore.Parameters.AddWithValue("@vid", videoId);
                restore.ExecuteNonQuery();

                MessageBox.Show("Returned. Penalty: " + penalty + " pesos");
            }

            LoadRentals();
            LoadVideos();
        }
        private void LoadRentals()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                string query = @"
                    SELECT r.RentalID, c.FullName, c.Contact, c.Email, v.Title, v.RentalPrice, r.DateRented, r.DueDate, r.DateReturned, r.Status
                    FROM Rentals r
                    JOIN Customers c ON r.CustomerID = c.CustomerID
                    JOIN Videos v ON r.VideoID = v.VideoID";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRentals.DataSource = dt;
            }
        }
        private void RentalForm_Load(object sender, EventArgs e)
        {
            dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRentals.MultiSelect = false;
            dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRentals.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvRentals.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRentals.DefaultCellStyle.Padding = new Padding(5);
            this.Size = new Size(1500, 600);
            this.MinimumSize = new Size(1500, 600);
            this.MaximumSize = new Size(1500, 600);
            LoadCustomers();
            LoadVideos();
            LoadRentals();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
