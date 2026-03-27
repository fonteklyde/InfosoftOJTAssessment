namespace InfosoftOJTAssessment
{
    partial class ReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvVideoReport = new DataGridView();
            label1 = new Label();
            dgvCustomerReport = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVideoReport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomerReport).BeginInit();
            SuspendLayout();
            // 
            // dgvVideoReport
            // 
            dgvVideoReport.AllowUserToAddRows = false;
            dgvVideoReport.AllowUserToDeleteRows = false;
            dgvVideoReport.BackgroundColor = Color.White;
            dgvVideoReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVideoReport.Location = new Point(12, 92);
            dgvVideoReport.Name = "dgvVideoReport";
            dgvVideoReport.ReadOnly = true;
            dgvVideoReport.RowHeadersWidth = 51;
            dgvVideoReport.Size = new Size(551, 440);
            dgvVideoReport.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(490, 9);
            label1.Name = "label1";
            label1.Size = new Size(207, 50);
            label1.TabIndex = 1;
            label1.Text = "Reports";
            // 
            // dgvCustomerReport
            // 
            dgvCustomerReport.AllowUserToAddRows = false;
            dgvCustomerReport.AllowUserToDeleteRows = false;
            dgvCustomerReport.BackgroundColor = Color.White;
            dgvCustomerReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomerReport.Location = new Point(615, 92);
            dgvCustomerReport.Name = "dgvCustomerReport";
            dgvCustomerReport.ReadOnly = true;
            dgvCustomerReport.RowHeadersWidth = 51;
            dgvCustomerReport.Size = new Size(555, 440);
            dgvCustomerReport.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.Location = new Point(178, 69);
            label2.Name = "label2";
            label2.Size = new Size(162, 20);
            label2.TabIndex = 3;
            label2.Text = "Video Inventory Report";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.Location = new Point(804, 69);
            label3.Name = "label3";
            label3.Size = new Size(167, 20);
            label3.TabIndex = 4;
            label3.Text = "Customer Rental Report";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "Go Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1182, 553);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvCustomerReport);
            Controls.Add(label1);
            Controls.Add(dgvVideoReport);
            Name = "ReportForm";
            Text = "BVS";
            Load += ReportForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVideoReport).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCustomerReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvVideoReport;
        private Label label1;
        private DataGridView dgvCustomerReport;
        private Label label2;
        private Label label3;
        private Button button1;
    }
}