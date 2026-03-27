namespace InfosoftOJTAssessment
{
    partial class RentalForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbCustomer = new ComboBox();
            cmbVideo = new ComboBox();
            dtpRentDate = new DateTimePicker();
            numQuantity = new NumericUpDown();
            btnRent = new Button();
            dgvRentals = new DataGridView();
            label7 = new Label();
            txtDueDate = new TextBox();
            btnReturn = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRentals).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(607, 9);
            label1.Name = "label1";
            label1.Size = new Size(306, 50);
            label1.TabIndex = 0;
            label1.Text = "Video Rental";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(37, 97);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 1;
            label2.Text = "Customer";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(37, 166);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 2;
            label3.Text = "Video";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(37, 236);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 3;
            label4.Text = "Rent Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Control;
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(37, 306);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 4;
            label5.Text = "Due Date";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.Control;
            label6.ForeColor = SystemColors.ControlText;
            label6.Location = new Point(37, 370);
            label6.Name = "label6";
            label6.Size = new Size(65, 20);
            label6.TabIndex = 5;
            label6.Text = "Quantity";
            // 
            // cmbCustomer
            // 
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(37, 120);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(241, 28);
            cmbCustomer.TabIndex = 6;
            // 
            // cmbVideo
            // 
            cmbVideo.FormattingEnabled = true;
            cmbVideo.Location = new Point(37, 189);
            cmbVideo.Name = "cmbVideo";
            cmbVideo.Size = new Size(241, 28);
            cmbVideo.TabIndex = 7;
            // 
            // dtpRentDate
            // 
            dtpRentDate.Location = new Point(37, 259);
            dtpRentDate.Name = "dtpRentDate";
            dtpRentDate.Size = new Size(241, 27);
            dtpRentDate.TabIndex = 8;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(37, 393);
            numQuantity.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(241, 27);
            numQuantity.TabIndex = 10;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnRent
            // 
            btnRent.BackColor = Color.Lime;
            btnRent.FlatStyle = FlatStyle.Popup;
            btnRent.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnRent.Location = new Point(94, 442);
            btnRent.Name = "btnRent";
            btnRent.Size = new Size(94, 29);
            btnRent.TabIndex = 11;
            btnRent.Text = "Rent";
            btnRent.UseVisualStyleBackColor = false;
            btnRent.Click += btnRent_Click;
            // 
            // dgvRentals
            // 
            dgvRentals.AllowUserToAddRows = false;
            dgvRentals.AllowUserToDeleteRows = false;
            dgvRentals.BackgroundColor = Color.White;
            dgvRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRentals.Location = new Point(297, 120);
            dgvRentals.Name = "dgvRentals";
            dgvRentals.ReadOnly = true;
            dgvRentals.RowHeadersWidth = 51;
            dgvRentals.Size = new Size(1173, 351);
            dgvRentals.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.Control;
            label7.ForeColor = SystemColors.ControlText;
            label7.Location = new Point(847, 97);
            label7.Name = "label7";
            label7.Size = new Size(102, 20);
            label7.TabIndex = 13;
            label7.Text = "Active Rentals";
            // 
            // txtDueDate
            // 
            txtDueDate.Location = new Point(37, 329);
            txtDueDate.Name = "txtDueDate";
            txtDueDate.ReadOnly = true;
            txtDueDate.Size = new Size(241, 27);
            txtDueDate.TabIndex = 14;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.Lime;
            btnReturn.FlatStyle = FlatStyle.Popup;
            btnReturn.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnReturn.Location = new Point(847, 489);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(94, 29);
            btnReturn.TabIndex = 15;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(37, 30);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 17;
            button1.Text = "Go Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // RentalForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1482, 553);
            Controls.Add(button1);
            Controls.Add(btnReturn);
            Controls.Add(txtDueDate);
            Controls.Add(label7);
            Controls.Add(dgvRentals);
            Controls.Add(btnRent);
            Controls.Add(numQuantity);
            Controls.Add(dtpRentDate);
            Controls.Add(cmbVideo);
            Controls.Add(cmbCustomer);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RentalForm";
            Text = "BVS";
            Load += RentalForm_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRentals).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbCustomer;
        private ComboBox cmbVideo;
        private DateTimePicker dtpRentDate;
        private NumericUpDown numQuantity;
        private Button btnRent;
        private DataGridView dgvRentals;
        private Label label7;
        private TextBox txtDueDate;
        private Button btnReturn;
        private Button button1;
    }
}