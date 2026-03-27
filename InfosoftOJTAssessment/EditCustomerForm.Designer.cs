namespace InfosoftOJTAssessment
{
    partial class EditCustomerForm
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
            btnAddCustomer = new Button();
            label2 = new Label();
            txtContact = new TextBox();
            label1 = new Label();
            txtFullName = new TextBox();
            label4 = new Label();
            button1 = new Button();
            label3 = new Label();
            txtEmail = new TextBox();
            SuspendLayout();
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.BackColor = Color.Lime;
            btnAddCustomer.FlatStyle = FlatStyle.Popup;
            btnAddCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAddCustomer.Location = new Point(464, 342);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(94, 29);
            btnAddCustomer.TabIndex = 12;
            btnAddCustomer.Text = "Save";
            btnAddCustomer.UseVisualStyleBackColor = false;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(437, 198);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 11;
            label2.Text = "Contact #";
            // 
            // txtContact
            // 
            txtContact.Location = new Point(437, 221);
            txtContact.Multiline = true;
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(289, 34);
            txtContact.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(437, 126);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 9;
            label1.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(437, 149);
            txtFullName.Multiline = true;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(289, 34);
            txtFullName.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(413, 46);
            label4.Name = "label4";
            label4.Size = new Size(342, 50);
            label4.TabIndex = 13;
            label4.Text = "Edit Customer";
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(596, 342);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 14;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(437, 269);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 16;
            label3.Text = "Email Address";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(437, 292);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(289, 34);
            txtEmail.TabIndex = 15;
            // 
            // EditCustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1182, 553);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(btnAddCustomer);
            Controls.Add(label2);
            Controls.Add(txtContact);
            Controls.Add(label1);
            Controls.Add(txtFullName);
            Name = "EditCustomerForm";
            Text = "BVS";
            Load += EditCustomerForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddCustomer;
        private Label label2;
        private TextBox txtContact;
        private Label label1;
        private TextBox txtFullName;
        private Label label4;
        private Button button1;
        private Label label3;
        private TextBox txtEmail;
    }
}