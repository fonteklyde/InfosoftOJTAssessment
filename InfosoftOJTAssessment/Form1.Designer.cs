namespace InfosoftOJTAssessment
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnCustomer = new Button();
            button2 = new Button();
            button3 = new Button();
            btnReport = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Showcard Gothic", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(289, 21);
            label1.Name = "label1";
            label1.Size = new Size(623, 74);
            label1.TabIndex = 0;
            label1.Text = "Bogsy Video Store";
            // 
            // btnCustomer
            // 
            btnCustomer.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCustomer.ForeColor = SystemColors.ActiveCaptionText;
            btnCustomer.Location = new Point(85, 148);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(193, 80);
            btnCustomer.TabIndex = 2;
            btnCustomer.Text = "Customer Library";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(359, 148);
            button2.Name = "button2";
            button2.Size = new Size(193, 80);
            button2.TabIndex = 3;
            button2.Text = "Video Library";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ActiveCaptionText;
            button3.Location = new Point(650, 148);
            button3.Name = "button3";
            button3.Size = new Size(193, 80);
            button3.TabIndex = 4;
            button3.Text = "Rental Module";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnReport
            // 
            btnReport.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnReport.ForeColor = SystemColors.ActiveCaptionText;
            btnReport.Location = new Point(925, 148);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(193, 80);
            btnReport.TabIndex = 5;
            btnReport.Text = "Reports";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1182, 553);
            Controls.Add(btnReport);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnCustomer);
            Controls.Add(label1);
            ForeColor = SystemColors.ButtonFace;
            Name = "Form1";
            Text = "BVS";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnCustomer;
        private Button button2;
        private Button button3;
        private Button btnReport;
    }
}
