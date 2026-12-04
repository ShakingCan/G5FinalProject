namespace G5FinalProject
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panel2 = new Panel();
            logout_btn = new Button();
            panel3 = new Panel();
            btn_students = new Button();
            btn_authors = new Button();
            btn_categories = new Button();
            btn_brrwsretrns = new Button();
            btn_books = new Button();
            btn_dashboard = new Button();
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            UCPanel = new Panel();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.BackColor = Color.DarkOliveGreen;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Controls.Add(logout_btn);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(btn_students);
            panel2.Controls.Add(btn_authors);
            panel2.Controls.Add(btn_categories);
            panel2.Controls.Add(btn_brrwsretrns);
            panel2.Controls.Add(btn_books);
            panel2.Controls.Add(btn_dashboard);
            panel2.Controls.Add(panel1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(446, 1055);
            panel2.TabIndex = 1;
            // 
            // logout_btn
            // 
            logout_btn.BackColor = Color.Transparent;
            logout_btn.Dock = DockStyle.Bottom;
            logout_btn.FlatAppearance.BorderSize = 0;
            logout_btn.FlatStyle = FlatStyle.Flat;
            logout_btn.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logout_btn.ForeColor = Color.Honeydew;
            logout_btn.Image = (Image)resources.GetObject("logout_btn.Image");
            logout_btn.ImageAlign = ContentAlignment.MiddleLeft;
            logout_btn.Location = new Point(0, 979);
            logout_btn.Margin = new Padding(3, 4, 3, 4);
            logout_btn.Name = "logout_btn";
            logout_btn.Padding = new Padding(29, 0, 166, 0);
            logout_btn.Size = new Size(446, 76);
            logout_btn.TabIndex = 14;
            logout_btn.Text = "Log Out";
            logout_btn.UseVisualStyleBackColor = false;
            logout_btn.Click += logout_btn_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 815);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(446, 164);
            panel3.TabIndex = 15;
            // 
            // btn_students
            // 
            btn_students.BackColor = Color.Transparent;
            btn_students.Dock = DockStyle.Top;
            btn_students.FlatAppearance.BorderSize = 0;
            btn_students.FlatStyle = FlatStyle.Flat;
            btn_students.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold);
            btn_students.ForeColor = Color.Honeydew;
            btn_students.Image = (Image)resources.GetObject("btn_students.Image");
            btn_students.ImageAlign = ContentAlignment.MiddleLeft;
            btn_students.Location = new Point(0, 708);
            btn_students.Margin = new Padding(3, 4, 3, 4);
            btn_students.Name = "btn_students";
            btn_students.Padding = new Padding(74, 0, 101, 0);
            btn_students.Size = new Size(446, 107);
            btn_students.TabIndex = 13;
            btn_students.Text = "Students";
            btn_students.UseVisualStyleBackColor = false;
            btn_students.Click += btn_students_Click;
            // 
            // btn_authors
            // 
            btn_authors.BackColor = Color.Transparent;
            btn_authors.Dock = DockStyle.Top;
            btn_authors.FlatAppearance.BorderSize = 0;
            btn_authors.FlatStyle = FlatStyle.Flat;
            btn_authors.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold);
            btn_authors.ForeColor = Color.Honeydew;
            btn_authors.Image = (Image)resources.GetObject("btn_authors.Image");
            btn_authors.ImageAlign = ContentAlignment.MiddleLeft;
            btn_authors.Location = new Point(0, 601);
            btn_authors.Margin = new Padding(3, 4, 3, 4);
            btn_authors.Name = "btn_authors";
            btn_authors.Padding = new Padding(74, 0, 111, 0);
            btn_authors.Size = new Size(446, 107);
            btn_authors.TabIndex = 12;
            btn_authors.Text = "Authors";
            btn_authors.UseVisualStyleBackColor = false;
            btn_authors.Click += btn_authors_Click;
            // 
            // btn_categories
            // 
            btn_categories.BackColor = Color.Transparent;
            btn_categories.Dock = DockStyle.Top;
            btn_categories.FlatAppearance.BorderSize = 0;
            btn_categories.FlatStyle = FlatStyle.Flat;
            btn_categories.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold);
            btn_categories.ForeColor = Color.Honeydew;
            btn_categories.Image = (Image)resources.GetObject("btn_categories.Image");
            btn_categories.ImageAlign = ContentAlignment.MiddleLeft;
            btn_categories.Location = new Point(0, 494);
            btn_categories.Margin = new Padding(3, 4, 3, 4);
            btn_categories.Name = "btn_categories";
            btn_categories.Padding = new Padding(79, 0, 86, 0);
            btn_categories.Size = new Size(446, 107);
            btn_categories.TabIndex = 11;
            btn_categories.Text = "Categories";
            btn_categories.UseVisualStyleBackColor = false;
            btn_categories.Click += btn_categories_Click;
            // 
            // btn_brrwsretrns
            // 
            btn_brrwsretrns.BackColor = Color.Transparent;
            btn_brrwsretrns.Dock = DockStyle.Top;
            btn_brrwsretrns.FlatAppearance.BorderSize = 0;
            btn_brrwsretrns.FlatStyle = FlatStyle.Flat;
            btn_brrwsretrns.Font = new Font("Palatino Linotype", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_brrwsretrns.ForeColor = Color.Honeydew;
            btn_brrwsretrns.Image = (Image)resources.GetObject("btn_brrwsretrns.Image");
            btn_brrwsretrns.ImageAlign = ContentAlignment.MiddleLeft;
            btn_brrwsretrns.Location = new Point(0, 387);
            btn_brrwsretrns.Margin = new Padding(3, 4, 3, 4);
            btn_brrwsretrns.Name = "btn_brrwsretrns";
            btn_brrwsretrns.Padding = new Padding(74, 0, 79, 0);
            btn_brrwsretrns.RightToLeft = RightToLeft.No;
            btn_brrwsretrns.Size = new Size(446, 107);
            btn_brrwsretrns.TabIndex = 10;
            btn_brrwsretrns.Text = "Borrows / Returns";
            btn_brrwsretrns.TextAlign = ContentAlignment.MiddleRight;
            btn_brrwsretrns.UseVisualStyleBackColor = false;
            btn_brrwsretrns.Click += btn_brrwsretrns_Click;
            // 
            // btn_books
            // 
            btn_books.BackColor = Color.Transparent;
            btn_books.Dock = DockStyle.Top;
            btn_books.FlatAppearance.BorderSize = 0;
            btn_books.FlatAppearance.MouseOverBackColor = Color.OliveDrab;
            btn_books.FlatStyle = FlatStyle.Flat;
            btn_books.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold);
            btn_books.ForeColor = Color.Honeydew;
            btn_books.Image = (Image)resources.GetObject("btn_books.Image");
            btn_books.ImageAlign = ContentAlignment.MiddleLeft;
            btn_books.Location = new Point(0, 280);
            btn_books.Margin = new Padding(3, 4, 3, 4);
            btn_books.Name = "btn_books";
            btn_books.Padding = new Padding(74, 0, 131, 0);
            btn_books.Size = new Size(446, 107);
            btn_books.TabIndex = 9;
            btn_books.Text = "Books";
            btn_books.UseVisualStyleBackColor = false;
            btn_books.Click += btn_books_Click;
            // 
            // btn_dashboard
            // 
            btn_dashboard.BackColor = Color.Transparent;
            btn_dashboard.Dock = DockStyle.Top;
            btn_dashboard.FlatAppearance.BorderSize = 0;
            btn_dashboard.FlatStyle = FlatStyle.Flat;
            btn_dashboard.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold);
            btn_dashboard.ForeColor = Color.Honeydew;
            btn_dashboard.Image = (Image)resources.GetObject("btn_dashboard.Image");
            btn_dashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btn_dashboard.Location = new Point(0, 173);
            btn_dashboard.Margin = new Padding(3, 4, 3, 4);
            btn_dashboard.Name = "btn_dashboard";
            btn_dashboard.Padding = new Padding(74, 0, 74, 0);
            btn_dashboard.Size = new Size(446, 107);
            btn_dashboard.TabIndex = 8;
            btn_dashboard.Text = "Dashboard";
            btn_dashboard.UseVisualStyleBackColor = false;
            btn_dashboard.Click += btn_dashboard_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(446, 173);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 27.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LightYellow;
            label1.Location = new Point(105, 32);
            label1.Name = "label1";
            label1.Size = new Size(197, 62);
            label1.TabIndex = 0;
            label1.Text = "Library ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.LemonChiffon;
            label2.Location = new Point(110, 87);
            label2.Name = "label2";
            label2.Size = new Size(296, 40);
            label2.TabIndex = 2;
            label2.Text = "Management System";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 29);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 113);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // UCPanel
            // 
            UCPanel.Dock = DockStyle.Fill;
            UCPanel.Location = new Point(446, 0);
            UCPanel.Margin = new Padding(3, 4, 3, 4);
            UCPanel.Name = "UCPanel";
            UCPanel.Size = new Size(1478, 1055);
            UCPanel.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(1924, 1055);
            Controls.Add(UCPanel);
            Controls.Add(panel2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LMS";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button btn_students;
        private Button btn_authors;
        private Button btn_categories;
        private Button btn_brrwsretrns;
        private Button btn_books;
        private Button btn_dashboard;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button logout_btn;
        private Panel UCPanel;
        private Panel panel3;
    }
}