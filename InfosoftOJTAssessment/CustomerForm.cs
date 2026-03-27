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
    public partial class CustomerForm : Form
    {
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                string query = "SELECT * FROM Customers";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }
        public CustomerForm()
        {
            this.Size = new Size(1200, 600);
            this.MinimumSize = new Size(1200, 600);
            this.MaximumSize = new Size(1200, 600);
            InitializeComponent();
            LoadCustomers();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(DbConfig.ConnectionString))
            {
                if (txtFullName.Text == "" || txtContact.Text == "" || txtEmail.Text == "")
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                string query = "INSERT INTO Customers (FullName, Contact, Email) VALUES (@FullName, @Contact, @Email)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Customer added successfully!");

                    txtFullName.Clear();
                    txtContact.Clear();
                    txtEmail.Clear();

                    LoadCustomers();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a customer first.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            int customerId = Convert.ToInt32(row.Cells["CustomerId"].Value);
            string fullName = row.Cells["FullName"].Value.ToString();
            string contact = row.Cells["Contact"].Value.ToString();
            string email = row.Cells["Email"].Value.ToString();

            EditCustomerForm editForm = new EditCustomerForm(customerId, fullName, contact, email);
            editForm.FormClosed += (s, args) => LoadCustomers(); // refresh grid after edit
            editForm.ShowDialog();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
