namespace G5FinalProject
{
    partial class ucAuthors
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucAuthors));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            Lastnamebox = new TextBox();
            Middlenamebox = new TextBox();
            Firstnamebox = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Addauthorbtn = new Button();
            Dateofbirthpicker = new DateTimePicker();
            Genderbox = new ComboBox();
            textBox1 = new TextBox();
            panel2 = new Panel();
            label7 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            pictureBox1 = new PictureBox();
            panel5 = new Panel();
            label8 = new Label();
            panel6 = new Panel();
            label4 = new Label();
            label9 = new Label();
            label10 = new Label();
            Authorlistview = new DataGridView();
            panel1 = new Panel();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Authorlistview).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Lastnamebox
            // 
            Lastnamebox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Lastnamebox.BorderStyle = BorderStyle.FixedSingle;
            Lastnamebox.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            Lastnamebox.Location = new Point(213, 272);
            Lastnamebox.Margin = new Padding(3, 4, 3, 4);
            Lastnamebox.Name = "Lastnamebox";
            Lastnamebox.Size = new Size(293, 47);
            Lastnamebox.TabIndex = 40;
            Lastnamebox.TextChanged += Lastnamebox_TextChanged;
            // 
            // Middlenamebox
            // 
            Middlenamebox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Middlenamebox.BorderStyle = BorderStyle.FixedSingle;
            Middlenamebox.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            Middlenamebox.Location = new Point(213, 193);
            Middlenamebox.Margin = new Padding(3, 4, 3, 4);
            Middlenamebox.Name = "Middlenamebox";
            Middlenamebox.Size = new Size(293, 47);
            Middlenamebox.TabIndex = 39;
            // 
            // Firstnamebox
            // 
            Firstnamebox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Firstnamebox.BorderStyle = BorderStyle.FixedSingle;
            Firstnamebox.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            Firstnamebox.Location = new Point(213, 115);
            Firstnamebox.Margin = new Padding(3, 4, 3, 4);
            Firstnamebox.Name = "Firstnamebox";
            Firstnamebox.Size = new Size(293, 47);
            Firstnamebox.TabIndex = 38;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label6.ForeColor = Color.DarkOliveGreen;
            label6.Location = new Point(25, 451);
            label6.Name = "label6";
            label6.Size = new Size(105, 32);
            label6.TabIndex = 36;
            label6.Text = "Gender:";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label5.ForeColor = Color.DarkOliveGreen;
            label5.Location = new Point(25, 364);
            label5.Name = "label5";
            label5.Size = new Size(168, 32);
            label5.TabIndex = 35;
            label5.Text = "Date of Birth:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label3.ForeColor = Color.DarkOliveGreen;
            label3.Location = new Point(25, 281);
            label3.Name = "label3";
            label3.Size = new Size(140, 32);
            label3.TabIndex = 33;
            label3.Text = "Last Name:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            label2.ForeColor = Color.DarkOliveGreen;
            label2.Location = new Point(25, 203);
            label2.Name = "label2";
            label2.Size = new Size(175, 32);
            label2.TabIndex = 32;
            label2.Text = "Middle Name:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkOliveGreen;
            label1.Location = new Point(25, 124);
            label1.Name = "label1";
            label1.Size = new Size(144, 32);
            label1.TabIndex = 31;
            label1.Text = "First Name:";
            label1.Click += label1_Click;
            // 
            // Addauthorbtn
            // 
            Addauthorbtn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Addauthorbtn.BackColor = Color.DarkOliveGreen;
            Addauthorbtn.FlatAppearance.BorderSize = 0;
            Addauthorbtn.FlatStyle = FlatStyle.Flat;
            Addauthorbtn.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Addauthorbtn.ForeColor = Color.Ivory;
            Addauthorbtn.Location = new Point(107, 556);
            Addauthorbtn.Margin = new Padding(3, 4, 3, 4);
            Addauthorbtn.Name = "Addauthorbtn";
            Addauthorbtn.Size = new Size(299, 59);
            Addauthorbtn.TabIndex = 44;
            Addauthorbtn.Text = "Add Author";
            Addauthorbtn.UseVisualStyleBackColor = false;
            Addauthorbtn.Click += Addauthorbtn_Click;
            // 
            // Dateofbirthpicker
            // 
            Dateofbirthpicker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Dateofbirthpicker.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            Dateofbirthpicker.Location = new Point(213, 353);
            Dateofbirthpicker.Margin = new Padding(3, 4, 3, 4);
            Dateofbirthpicker.Name = "Dateofbirthpicker";
            Dateofbirthpicker.Size = new Size(293, 47);
            Dateofbirthpicker.TabIndex = 45;
            // 
            // Genderbox
            // 
            Genderbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Genderbox.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            Genderbox.FormattingEnabled = true;
            Genderbox.Items.AddRange(new object[] { "Male", "Female" });
            Genderbox.Location = new Point(213, 436);
            Genderbox.Margin = new Padding(3, 4, 3, 4);
            Genderbox.Name = "Genderbox";
            Genderbox.Size = new Size(293, 49);
            Genderbox.TabIndex = 46;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            textBox1.Location = new Point(22, 84);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(1099, 47);
            textBox1.TabIndex = 50;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Ivory;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(Lastnamebox);
            panel2.Controls.Add(Middlenamebox);
            panel2.Controls.Add(Addauthorbtn);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(Firstnamebox);
            panel2.Controls.Add(Dateofbirthpicker);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(Genderbox);
            panel2.Controls.Add(label5);
            panel2.ForeColor = Color.PaleGreen;
            panel2.Location = new Point(19, 175);
            panel2.Name = "panel2";
            panel2.Size = new Size(525, 682);
            panel2.TabIndex = 53;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Ivory;
            label7.Location = new Point(21, 15);
            label7.Name = "label7";
            label7.Size = new Size(206, 42);
            label7.TabIndex = 52;
            label7.Text = "Author Info";
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.Ivory;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(textBox1);
            panel3.ForeColor = Color.PaleGreen;
            panel3.Location = new Point(565, 175);
            panel3.Name = "panel3";
            panel3.Size = new Size(1146, 153);
            panel3.TabIndex = 55;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkOliveGreen;
            panel4.Controls.Add(label7);
            panel4.Location = new Point(19, 175);
            panel4.Name = "panel4";
            panel4.Size = new Size(525, 72);
            panel4.TabIndex = 53;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1730, 154);
            pictureBox1.TabIndex = 56;
            pictureBox1.TabStop = false;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel5.BackColor = Color.DarkOliveGreen;
            panel5.Controls.Add(label8);
            panel5.Location = new Point(565, 175);
            panel5.Name = "panel5";
            panel5.Size = new Size(1146, 72);
            panel5.TabIndex = 54;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Ivory;
            label8.Location = new Point(19, 15);
            label8.Name = "label8";
            label8.Size = new Size(248, 42);
            label8.TabIndex = 52;
            label8.Text = "Search Author";
            // 
            // panel6
            // 
            panel6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel6.BackColor = Color.DarkOliveGreen;
            panel6.Controls.Add(label4);
            panel6.Location = new Point(565, 351);
            panel6.Name = "panel6";
            panel6.Size = new Size(1146, 72);
            panel6.TabIndex = 55;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Ivory;
            label4.Location = new Point(19, 15);
            label4.Name = "label4";
            label4.Size = new Size(269, 42);
            label4.TabIndex = 52;
            label4.Text = "Author Records";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.BackColor = Color.Beige;
            label9.Font = new Font("Palatino Linotype", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkOliveGreen;
            label9.Location = new Point(19, 23);
            label9.Name = "label9";
            label9.Size = new Size(245, 80);
            label9.TabIndex = 57;
            label9.Text = "Authors";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.BackColor = Color.Beige;
            label10.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Olive;
            label10.Location = new Point(23, 91);
            label10.Name = "label10";
            label10.Size = new Size(429, 37);
            label10.TabIndex = 58;
            label10.Text = "Manage and view author records";
            // 
            // Authorlistview
            // 
            Authorlistview.AllowUserToAddRows = false;
            Authorlistview.AllowUserToDeleteRows = false;
            Authorlistview.AllowUserToResizeColumns = false;
            Authorlistview.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            Authorlistview.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            Authorlistview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Authorlistview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Authorlistview.BackgroundColor = Color.Ivory;
            Authorlistview.BorderStyle = BorderStyle.Fixed3D;
            Authorlistview.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            Authorlistview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Plum;
            dataGridViewCellStyle2.Font = new Font("Palatino Linotype", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Khaki;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.Honeydew;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            Authorlistview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            Authorlistview.ColumnHeadersHeight = 40;
            Authorlistview.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.WindowFrame;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.PaleGreen;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            Authorlistview.DefaultCellStyle = dataGridViewCellStyle3;
            Authorlistview.Enabled = false;
            Authorlistview.GridColor = SystemColors.Info;
            Authorlistview.Location = new Point(0, 70);
            Authorlistview.Margin = new Padding(3, 4, 3, 4);
            Authorlistview.MultiSelect = false;
            Authorlistview.Name = "Authorlistview";
            Authorlistview.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.ControlDark;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            Authorlistview.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            Authorlistview.RowHeadersVisible = false;
            Authorlistview.RowHeadersWidth = 51;
            Authorlistview.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Authorlistview.RowsDefaultCellStyle = dataGridViewCellStyle5;
            Authorlistview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Authorlistview.ShowCellErrors = false;
            Authorlistview.ShowCellToolTips = false;
            Authorlistview.ShowEditingIcon = false;
            Authorlistview.ShowRowErrors = false;
            Authorlistview.Size = new Size(1143, 430);
            Authorlistview.TabIndex = 59;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Ivory;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Authorlistview);
            panel1.ForeColor = Color.PaleGreen;
            panel1.Location = new Point(565, 351);
            panel1.Name = "panel1";
            panel1.Size = new Size(1146, 506);
            panel1.TabIndex = 54;
            // 
            // ucAuthors
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Controls.Add(pictureBox1);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucAuthors";
            Size = new Size(1730, 1388);
            Load += ucAuthors_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Authorlistview).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Lastnamebox;
        private TextBox Middlenamebox;
        private TextBox Firstnamebox;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button Addauthorbtn;
        private DateTimePicker Dateofbirthpicker;
        private ComboBox Genderbox;
        private TextBox textBox1;
        private Panel panel2;
        private Label label7;
        private Panel panel3;
        private Panel panel4;
        private PictureBox pictureBox1;
        private Panel panel5;
        private Label label8;
        private Panel panel6;
        private Label label4;
        private Label label9;
        private Label label10;
        private DataGridView Authorlistview;
        private Panel panel1;
    }
}
