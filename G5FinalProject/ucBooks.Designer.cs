namespace G5FinalProject
{
    partial class ucBooks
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucBooks));
            Availablecopiesbox = new TextBox();
            ISBNbox = new TextBox();
            Descriptionbox = new TextBox();
            Titlebox = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            Addbtn = new Button();
            status_cbox = new ComboBox();
            category_cbox = new ComboBox();
            author_cbox = new ComboBox();
            books_data = new DataGridView();
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            panel3 = new Panel();
            panel4 = new Panel();
            label10 = new Label();
            total_books_count = new Label();
            panel5 = new Panel();
            panel6 = new Panel();
            total_copies_count = new Label();
            label12 = new Label();
            label11 = new Label();
            label13 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)books_data).BeginInit();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Availablecopiesbox
            // 
            Availablecopiesbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Availablecopiesbox.BackColor = Color.MintCream;
            Availablecopiesbox.BorderStyle = BorderStyle.FixedSingle;
            Availablecopiesbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Availablecopiesbox.Location = new Point(190, 324);
            Availablecopiesbox.Margin = new Padding(3, 4, 3, 4);
            Availablecopiesbox.Name = "Availablecopiesbox";
            Availablecopiesbox.Size = new Size(209, 34);
            Availablecopiesbox.TabIndex = 43;
            // 
            // ISBNbox
            // 
            ISBNbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ISBNbox.BackColor = Color.MintCream;
            ISBNbox.BorderStyle = BorderStyle.FixedSingle;
            ISBNbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            ISBNbox.Location = new Point(190, 15);
            ISBNbox.Margin = new Padding(3, 4, 3, 4);
            ISBNbox.Name = "ISBNbox";
            ISBNbox.Size = new Size(209, 34);
            ISBNbox.TabIndex = 40;
            // 
            // Descriptionbox
            // 
            Descriptionbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Descriptionbox.BackColor = Color.MintCream;
            Descriptionbox.BorderStyle = BorderStyle.FixedSingle;
            Descriptionbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Descriptionbox.Location = new Point(190, 105);
            Descriptionbox.Margin = new Padding(3, 4, 3, 4);
            Descriptionbox.Multiline = true;
            Descriptionbox.Name = "Descriptionbox";
            Descriptionbox.Size = new Size(209, 106);
            Descriptionbox.TabIndex = 39;
            // 
            // Titlebox
            // 
            Titlebox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Titlebox.BackColor = Color.MintCream;
            Titlebox.BorderStyle = BorderStyle.FixedSingle;
            Titlebox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            Titlebox.Location = new Point(190, 60);
            Titlebox.Margin = new Padding(3, 4, 3, 4);
            Titlebox.Name = "Titlebox";
            Titlebox.Size = new Size(209, 34);
            Titlebox.TabIndex = 38;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label7.ForeColor = Color.Ivory;
            label7.Location = new Point(15, 373);
            label7.Name = "label7";
            label7.Size = new Size(86, 31);
            label7.TabIndex = 37;
            label7.Text = "Status:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label6.ForeColor = Color.Ivory;
            label6.Location = new Point(15, 325);
            label6.Name = "label6";
            label6.Size = new Size(142, 31);
            label6.TabIndex = 36;
            label6.Text = "Avl. Copies:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label5.ForeColor = Color.Ivory;
            label5.Location = new Point(15, 275);
            label5.Name = "label5";
            label5.Size = new Size(94, 31);
            label5.TabIndex = 35;
            label5.Text = "Author:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label4.ForeColor = Color.Ivory;
            label4.Location = new Point(15, 227);
            label4.Name = "label4";
            label4.Size = new Size(117, 31);
            label4.TabIndex = 34;
            label4.Text = "Category:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label3.ForeColor = Color.Ivory;
            label3.Location = new Point(15, 15);
            label3.Name = "label3";
            label3.Size = new Size(77, 31);
            label3.TabIndex = 33;
            label3.Text = "ISBN:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label2.ForeColor = Color.Ivory;
            label2.Location = new Point(15, 107);
            label2.Name = "label2";
            label2.Size = new Size(143, 31);
            label2.TabIndex = 32;
            label2.Text = "Description:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold);
            label1.ForeColor = Color.Ivory;
            label1.Location = new Point(15, 61);
            label1.Name = "label1";
            label1.Size = new Size(69, 31);
            label1.TabIndex = 31;
            label1.Text = "Title:";
            // 
            // Addbtn
            // 
            Addbtn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Addbtn.BackColor = Color.Beige;
            Addbtn.FlatAppearance.BorderSize = 2;
            Addbtn.FlatStyle = FlatStyle.Flat;
            Addbtn.Font = new Font("Palatino Linotype", 12F, FontStyle.Bold);
            Addbtn.ForeColor = Color.DarkOliveGreen;
            Addbtn.Location = new Point(92, 428);
            Addbtn.Margin = new Padding(3, 4, 3, 4);
            Addbtn.Name = "Addbtn";
            Addbtn.Size = new Size(226, 53);
            Addbtn.TabIndex = 45;
            Addbtn.Text = "Add";
            Addbtn.UseVisualStyleBackColor = false;
            Addbtn.Click += Addbtn_Click;
            // 
            // status_cbox
            // 
            status_cbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            status_cbox.BackColor = Color.MintCream;
            status_cbox.FlatStyle = FlatStyle.System;
            status_cbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            status_cbox.ForeColor = Color.Black;
            status_cbox.FormattingEnabled = true;
            status_cbox.Location = new Point(190, 372);
            status_cbox.Margin = new Padding(3, 4, 3, 4);
            status_cbox.Name = "status_cbox";
            status_cbox.Size = new Size(209, 36);
            status_cbox.TabIndex = 46;
            // 
            // category_cbox
            // 
            category_cbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            category_cbox.BackColor = Color.MintCream;
            category_cbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            category_cbox.ForeColor = Color.Black;
            category_cbox.FormattingEnabled = true;
            category_cbox.Location = new Point(190, 225);
            category_cbox.Margin = new Padding(3, 4, 3, 4);
            category_cbox.Name = "category_cbox";
            category_cbox.Size = new Size(209, 36);
            category_cbox.TabIndex = 47;
            category_cbox.Text = "Select category...";
            // 
            // author_cbox
            // 
            author_cbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            author_cbox.BackColor = Color.MintCream;
            author_cbox.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            author_cbox.ForeColor = Color.Black;
            author_cbox.FormattingEnabled = true;
            author_cbox.Location = new Point(190, 272);
            author_cbox.Margin = new Padding(3, 4, 3, 4);
            author_cbox.Name = "author_cbox";
            author_cbox.Size = new Size(209, 36);
            author_cbox.TabIndex = 48;
            author_cbox.Text = "Select author...";
            // 
            // books_data
            // 
            books_data.AllowUserToAddRows = false;
            books_data.AllowUserToDeleteRows = false;
            books_data.AllowUserToResizeColumns = false;
            books_data.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            books_data.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            books_data.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            books_data.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            books_data.BackgroundColor = Color.Ivory;
            books_data.BorderStyle = BorderStyle.Fixed3D;
            books_data.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            books_data.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.Plum;
            dataGridViewCellStyle2.Font = new Font("Palatino Linotype", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Khaki;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = Color.Honeydew;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            books_data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            books_data.ColumnHeadersHeight = 25;
            books_data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.WindowFrame;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            books_data.DefaultCellStyle = dataGridViewCellStyle3;
            books_data.Enabled = false;
            books_data.GridColor = Color.WhiteSmoke;
            books_data.Location = new Point(420, 15);
            books_data.Margin = new Padding(3, 4, 3, 4);
            books_data.MultiSelect = false;
            books_data.Name = "books_data";
            books_data.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = SystemColors.ControlDark;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            books_data.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            books_data.RowHeadersVisible = false;
            books_data.RowHeadersWidth = 51;
            books_data.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Palatino Linotype", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            books_data.RowsDefaultCellStyle = dataGridViewCellStyle5;
            books_data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            books_data.ShowCellErrors = false;
            books_data.ShowCellToolTips = false;
            books_data.ShowEditingIcon = false;
            books_data.ShowRowErrors = false;
            books_data.Size = new Size(1000, 609);
            books_data.TabIndex = 49;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.DarkOliveGreen;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(author_cbox);
            panel1.Controls.Add(category_cbox);
            panel1.Controls.Add(books_data);
            panel1.Controls.Add(status_cbox);
            panel1.Controls.Add(Addbtn);
            panel1.Controls.Add(Availablecopiesbox);
            panel1.Controls.Add(ISBNbox);
            panel1.Controls.Add(Descriptionbox);
            panel1.Controls.Add(Titlebox);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(19, 321);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1441, 643);
            panel1.TabIndex = 51;
            panel1.Paint += panel1_Paint;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button2.BackColor = Color.Beige;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Palatino Linotype", 12F, FontStyle.Bold);
            button2.ForeColor = Color.DarkOliveGreen;
            button2.Location = new Point(92, 564);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(226, 53);
            button2.TabIndex = 51;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.Beige;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Palatino Linotype", 12F, FontStyle.Bold);
            button1.ForeColor = Color.DarkOliveGreen;
            button1.Location = new Point(92, 496);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(226, 53);
            button1.TabIndex = 50;
            button1.Text = "Edit";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkOliveGreen;
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(19, 172);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(726, 131);
            panel3.TabIndex = 53;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.Ivory;
            panel4.Controls.Add(label10);
            panel4.Controls.Add(total_books_count);
            panel4.Location = new Point(15, 11);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(694, 104);
            panel4.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.DarkOliveGreen;
            label10.Location = new Point(28, 33);
            label10.Name = "label10";
            label10.Size = new Size(171, 38);
            label10.TabIndex = 50;
            label10.Text = "Total Books";
            // 
            // total_books_count
            // 
            total_books_count.AutoSize = true;
            total_books_count.BackColor = Color.Transparent;
            total_books_count.Font = new Font("Palatino Linotype", 30F, FontStyle.Bold);
            total_books_count.ForeColor = Color.DarkOliveGreen;
            total_books_count.Location = new Point(405, 19);
            total_books_count.Name = "total_books_count";
            total_books_count.RightToLeft = RightToLeft.No;
            total_books_count.Size = new Size(54, 67);
            total_books_count.TabIndex = 51;
            total_books_count.Text = "0";
            total_books_count.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel5
            // 
            panel5.BackColor = Color.DarkOliveGreen;
            panel5.Controls.Add(panel6);
            panel5.Location = new Point(765, 172);
            panel5.Margin = new Padding(3, 4, 3, 4);
            panel5.Name = "panel5";
            panel5.Size = new Size(695, 131);
            panel5.TabIndex = 54;
            // 
            // panel6
            // 
            panel6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel6.BackColor = Color.Ivory;
            panel6.Controls.Add(total_copies_count);
            panel6.Controls.Add(label12);
            panel6.Location = new Point(17, 11);
            panel6.Margin = new Padding(3, 4, 3, 4);
            panel6.Name = "panel6";
            panel6.Size = new Size(657, 104);
            panel6.TabIndex = 0;
            // 
            // total_copies_count
            // 
            total_copies_count.AutoSize = true;
            total_copies_count.Font = new Font("Palatino Linotype", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            total_copies_count.ForeColor = Color.DarkOliveGreen;
            total_copies_count.Location = new Point(411, 19);
            total_copies_count.Name = "total_copies_count";
            total_copies_count.RightToLeft = RightToLeft.No;
            total_copies_count.Size = new Size(51, 63);
            total_copies_count.TabIndex = 51;
            total_copies_count.Text = "0";
            total_copies_count.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.DarkOliveGreen;
            label12.Location = new Point(25, 33);
            label12.Name = "label12";
            label12.Size = new Size(195, 38);
            label12.TabIndex = 50;
            label12.Text = "Out of Copies";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.BackColor = Color.Beige;
            label11.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Olive;
            label11.Location = new Point(23, 91);
            label11.Name = "label11";
            label11.Size = new Size(406, 37);
            label11.TabIndex = 61;
            label11.Text = "Manage and view book records";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.BackColor = Color.Beige;
            label13.Font = new Font("Palatino Linotype", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.DarkOliveGreen;
            label13.Location = new Point(19, 23);
            label13.Name = "label13";
            label13.Size = new Size(200, 80);
            label13.TabIndex = 60;
            label13.Text = "Books";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1483, 155);
            pictureBox1.TabIndex = 59;
            pictureBox1.TabStop = false;
            // 
            // ucBooks
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(label11);
            Controls.Add(label13);
            Controls.Add(pictureBox1);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucBooks";
            Size = new Size(1483, 1141);
            Load += ucBooks_Load;
            ((System.ComponentModel.ISupportInitialize)books_data).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Availablecopiesbox;
        private TextBox Categorybox;
        private TextBox ISBNbox;
        private TextBox Descriptionbox;
        private TextBox Titlebox;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button Addbtn;
        private ComboBox status_cbox;
        private ComboBox category_cbox;
        private ComboBox author_cbox;
        private DataGridView books_data;
        private Panel panel1;
        private Panel panel3;
        private Panel panel4;
        private Label label10;
        private Label total_books_count;
        private Panel panel5;
        private Panel panel6;
        private Label total_copies_count;
        private Label label12;
        private Button button2;
        private Button button1;
        private Label label11;
        private Label label13;
        private PictureBox pictureBox1;
    }
}
