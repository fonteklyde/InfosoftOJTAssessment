namespace InfosoftOJTAssessment
{
    partial class VideoLibrary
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
            txtTitle = new TextBox();
            cmbCategory = new ComboBox();
            numMaxDays = new NumericUpDown();
            dataGridViewVideos = new DataGridView();
            label6 = new Label();
            btnAddVideo = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            numQuantity = new NumericUpDown();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numMaxDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVideos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(430, 12);
            label1.Name = "label1";
            label1.Size = new Size(330, 50);
            label1.TabIndex = 0;
            label1.Text = "Video Library";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Control;
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(49, 91);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 1;
            label2.Text = "Title";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Control;
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(49, 150);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 2;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Control;
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(49, 218);
            label4.Name = "label4";
            label4.Size = new Size(127, 20);
            label4.TabIndex = 3;
            label4.Text = "Days to be rented";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Control;
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(49, 285);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 4;
            label5.Text = "Quantity";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(49, 114);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(186, 27);
            txtTitle.TabIndex = 5;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "VCD", "DVD" });
            cmbCategory.Location = new Point(49, 173);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(186, 28);
            cmbCategory.TabIndex = 6;
            // 
            // numMaxDays
            // 
            numMaxDays.Location = new Point(49, 241);
            numMaxDays.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            numMaxDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaxDays.Name = "numMaxDays";
            numMaxDays.Size = new Size(186, 27);
            numMaxDays.TabIndex = 7;
            numMaxDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dataGridViewVideos
            // 
            dataGridViewVideos.AllowUserToAddRows = false;
            dataGridViewVideos.AllowUserToDeleteRows = false;
            dataGridViewVideos.BackgroundColor = Color.White;
            dataGridViewVideos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewVideos.Location = new Point(272, 114);
            dataGridViewVideos.Name = "dataGridViewVideos";
            dataGridViewVideos.ReadOnly = true;
            dataGridViewVideos.RowHeadersWidth = 51;
            dataGridViewVideos.Size = new Size(898, 315);
            dataGridViewVideos.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.Control;
            label6.ForeColor = SystemColors.ControlText;
            label6.Location = new Point(662, 91);
            label6.Name = "label6";
            label6.Size = new Size(98, 20);
            label6.TabIndex = 10;
            label6.Text = "List of Videos";
            // 
            // btnAddVideo
            // 
            btnAddVideo.BackColor = Color.Lime;
            btnAddVideo.FlatAppearance.BorderSize = 0;
            btnAddVideo.FlatStyle = FlatStyle.Popup;
            btnAddVideo.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAddVideo.ForeColor = SystemColors.ControlText;
            btnAddVideo.Location = new Point(91, 354);
            btnAddVideo.Name = "btnAddVideo";
            btnAddVideo.Size = new Size(94, 29);
            btnAddVideo.TabIndex = 11;
            btnAddVideo.Text = "Save";
            btnAddVideo.UseVisualStyleBackColor = false;
            btnAddVideo.Click += btnAddVideo_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatStyle = FlatStyle.Popup;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(855, 435);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Gold;
            btnEdit.FlatStyle = FlatStyle.Popup;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(521, 435);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(49, 308);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(186, 27);
            numQuantity.TabIndex = 14;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 21);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 15;
            button1.Text = "Go Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // VideoLibrary
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1182, 553);
            Controls.Add(button1);
            Controls.Add(numQuantity);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnAddVideo);
            Controls.Add(label6);
            Controls.Add(dataGridViewVideos);
            Controls.Add(numMaxDays);
            Controls.Add(cmbCategory);
            Controls.Add(txtTitle);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "VideoLibrary";
            Text = "BVS";
            Load += VideoLibrary_Load;
            ((System.ComponentModel.ISupportInitialize)numMaxDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewVideos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtTitle;
        private ComboBox cmbCategory;
        private NumericUpDown numMaxDays;
        private DataGridView dataGridViewVideos;
        private Label label6;
        private Button btnAddVideo;
        private Button btnDelete;
        private Button btnEdit;
        private NumericUpDown numQuantity;
        private Button button1;
    }
}