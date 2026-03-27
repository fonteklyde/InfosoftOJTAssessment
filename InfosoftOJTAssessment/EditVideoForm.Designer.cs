namespace InfosoftOJTAssessment
{
    partial class EditVideoForm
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
            numQuantity = new NumericUpDown();
            btnAddVideo = new Button();
            numMaxDays = new NumericUpDown();
            cmbCategory = new ComboBox();
            txtTitle = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxDays).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(465, 43);
            label1.Name = "label1";
            label1.Size = new Size(248, 50);
            label1.TabIndex = 0;
            label1.Text = "Edit Video";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(512, 348);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(151, 27);
            numQuantity.TabIndex = 23;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddVideo
            // 
            btnAddVideo.BackColor = Color.Lime;
            btnAddVideo.FlatStyle = FlatStyle.Popup;
            btnAddVideo.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAddVideo.Location = new Point(465, 409);
            btnAddVideo.Name = "btnAddVideo";
            btnAddVideo.Size = new Size(94, 29);
            btnAddVideo.TabIndex = 22;
            btnAddVideo.Text = "Save";
            btnAddVideo.UseVisualStyleBackColor = false;
            btnAddVideo.Click += btnAddVideo_Click;
            // 
            // numMaxDays
            // 
            numMaxDays.Location = new Point(512, 281);
            numMaxDays.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numMaxDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaxDays.Name = "numMaxDays";
            numMaxDays.Size = new Size(151, 27);
            numMaxDays.TabIndex = 21;
            numMaxDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "VCD", "DVD" });
            cmbCategory.Location = new Point(512, 213);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(151, 28);
            cmbCategory.TabIndex = 20;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(512, 154);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(151, 27);
            txtTitle.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Control;
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(512, 325);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 18;
            label5.Text = "Quantity";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(512, 258);
            label4.Name = "label4";
            label4.Size = new Size(127, 20);
            label4.TabIndex = 17;
            label4.Text = "Days to be rented";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(512, 190);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 16;
            label3.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(512, 131);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 15;
            label2.Text = "Title";
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(619, 409);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 24;
            button1.Text = "Cancel";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // EditVideoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1182, 553);
            Controls.Add(button1);
            Controls.Add(numQuantity);
            Controls.Add(btnAddVideo);
            Controls.Add(numMaxDays);
            Controls.Add(cmbCategory);
            Controls.Add(txtTitle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EditVideoForm";
            Text = "BVS";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxDays).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numQuantity;
        private Button btnAddVideo;
        private NumericUpDown numMaxDays;
        private ComboBox cmbCategory;
        private TextBox txtTitle;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button button1;
    }
}