namespace InfosoftOJTAssessment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            
            InitializeComponent();
            this.Size = new Size(1200, 600);
            this.MinimumSize = new Size(1200, 600);
            this.MaximumSize = new Size(1200, 600);
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            CustomerForm customer = new CustomerForm();
            customer.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            VideoLibrary video = new VideoLibrary();
            video.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            RentalForm rental = new RentalForm();
            rental.Show();
            this.Hide();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm report = new ReportForm();
            report.Show();
            this.Hide();
        }
    }
}
