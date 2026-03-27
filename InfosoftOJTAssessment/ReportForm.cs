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
    public partial class ReportForm : Form
    {
        private void LoadVideoReport()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT 
                        v.Title,
                        v.Category,
                        v.Quantity AS TotalQuantity,
                        COUNT(r.RentalID) AS RentedQuantity
                    FROM Videos v
                    LEFT JOIN Rentals r 
                        ON v.VideoID = r.VideoID AND r.Status = 'RENTED'
                    WHERE v.IsDeleted = 0
                    GROUP BY v.VideoID, v.Title, v.Category, v.Quantity
                    ORDER BY v.Title ASC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVideoReport.DataSource = dt;
            }
        }
        private void LoadCustomerRentalReport()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(@"
                    SELECT 
                        c.FullName,
                        v.Title,
                        r.DateRented,
                        r.DueDate
                    FROM Rentals r
                    JOIN Customers c ON r.CustomerID = c.CustomerID
                    JOIN Videos v ON r.VideoID = v.VideoID
                    WHERE r.Status = 'RENTED'
                    ORDER BY c.FullName", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCustomerReport.DataSource = dt;
            }
        }
        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            dgvCustomerReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomerReport.MultiSelect = false;
            dgvCustomerReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVideoReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVideoReport.MultiSelect = false;
            dgvVideoReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadCustomerRentalReport();
            LoadVideoReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
