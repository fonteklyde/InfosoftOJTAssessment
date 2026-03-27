using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InfosoftOJTAssessment
{
    public partial class EditCustomerForm : Form
    {
        private int customerId;
        public EditCustomerForm(int id, string fullName, string contact, string email)
        {
            InitializeComponent();

            customerId = id;
            txtFullName.Text = fullName;
            txtContact.Text = contact;
            txtEmail.Text = email;
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                con.Open();

                string query = @"UPDATE Customers 
                         SET FullName = @FullName,
                             Contact = @Contact,
                            Email = @Email
                         WHERE CustomerId = @CustomerId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Customer updated successfully!");
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditCustomerForm_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1200, 600);
            this.MinimumSize = new Size(1200, 600);
            this.MaximumSize = new Size(1200, 600);
        }
    }
}
