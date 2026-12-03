namespace G5FinalProject
{
    partial class ucBorrows_Returns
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucBorrows_Returns));
            Remarksbox = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            Borrowdatepicker = new DateTimePicker();
            BorrowRecordView = new DataGridView();
            Studentidnobox = new ComboBox();
            ISBNbox = new ComboBox();
            label3 = new Label();
            Returndatepicker = new DateTimePicker();
            Addbtn = new Button();
            editbtn = new Button();
            EditPanel = new Panel();
            panel1 = new Panel();
            label6 = new Label();
            Cancelbtn = new Button();
            Applybtn = new Button();
            label10 = new Label();
            label9 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel3 = new Panel();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)BorrowRecordView).BeginInit();
            EditPanel.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // Remarksbox
            // 
            Remarksbox.Font = new Font("Segoe UI", 18F);
            Remarksbox.Location = new Point(181, 144);
            Remarksbox.Margin = new Padding(3, 4, 3, 4);
            Remarksbox.Name = "Remarksbox";
            Remarksbox.Size = new Size(477, 47);
            Remarksbox.TabIndex = 43;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label5.ForeColor = Color.DarkOliveGreen;
            label5.Location = new Point(17, 212);
            label5.Name = "label5";
            label5.Size = new Size(73, 31);
            label5.TabIndex = 36;
            label5.Text = "ISBN:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label4.ForeColor = Color.DarkOliveGreen;
            label4.Location = new Point(16, 151);
            label4.Name = "label4";
            label4.Size = new Size(111, 31);
            label4.TabIndex = 35;
            label4.Text = "Remarks:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.ForeColor = Color.DarkOliveGreen;
            label2.Location = new Point(17, 143);
            label2.Name = "label2";
            label2.Size = new Size(152, 31);
            label2.TabIndex = 33;
            label2.Text = "Borrow date:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.ForeColor = Color.DarkOliveGreen;
            label1.Location = new Point(17, 72);
            label1.Name = "label1";
            label1.Size = new Size(174, 31);
            label1.TabIndex = 32;
            label1.Text = "Student ID no.:";
            // 
            // Borrowdatepicker
            // 
            Borrowdatepicker.Font = new Font("Segoe UI", 13.8F);
            Borrowdatepicker.Location = new Point(228, 139);
            Borrowdatepicker.Margin = new Padding(3, 4, 3, 4);
            Borrowdatepicker.Name = "Borrowdatepicker";
            Borrowdatepicker.Size = new Size(440, 38);
            Borrowdatepicker.TabIndex = 45;
            // 
            // BorrowRecordView
            // 
            BorrowRecordView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            BorrowRecordView.BackgroundColor = Color.Ivory;
            BorrowRecordView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BorrowRecordView.GridColor = Color.Black;
            BorrowRecordView.Location = new Point(762, 186);
            BorrowRecordView.Margin = new Padding(3, 4, 3, 4);
            BorrowRecordView.Name = "BorrowRecordView";
            BorrowRecordView.RowHeadersWidth = 51;
            BorrowRecordView.Size = new Size(684, 457);
            BorrowRecordView.TabIndex = 47;
            // 
            // Studentidnobox
            // 
            Studentidnobox.DropDownStyle = ComboBoxStyle.DropDownList;
            Studentidnobox.Font = new Font("Segoe UI", 13.8F);
            Studentidnobox.FormattingEnabled = true;
            Studentidnobox.Location = new Point(228, 68);
            Studentidnobox.Margin = new Padding(3, 4, 3, 4);
            Studentidnobox.Name = "Studentidnobox";
            Studentidnobox.Size = new Size(301, 39);
            Studentidnobox.TabIndex = 48;
            // 
            // ISBNbox
            // 
            ISBNbox.DropDownStyle = ComboBoxStyle.DropDownList;
            ISBNbox.Font = new Font("Segoe UI", 13.8F);
            ISBNbox.FormattingEnabled = true;
            ISBNbox.Location = new Point(228, 208);
            ISBNbox.Margin = new Padding(3, 4, 3, 4);
            ISBNbox.Name = "ISBNbox";
            ISBNbox.Size = new Size(301, 39);
            ISBNbox.TabIndex = 49;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label3.ForeColor = Color.DarkOliveGreen;
            label3.Location = new Point(16, 79);
            label3.Name = "label3";
            label3.Size = new Size(145, 31);
            label3.TabIndex = 34;
            label3.Text = "Return date:";
            // 
            // Returndatepicker
            // 
            Returndatepicker.Font = new Font("Segoe UI", 18F);
            Returndatepicker.Location = new Point(181, 71);
            Returndatepicker.Margin = new Padding(3, 4, 3, 4);
            Returndatepicker.Name = "Returndatepicker";
            Returndatepicker.Size = new Size(477, 47);
            Returndatepicker.TabIndex = 46;
            // 
            // Addbtn
            // 
            Addbtn.BackColor = Color.DarkOliveGreen;
            Addbtn.FlatAppearance.BorderSize = 0;
            Addbtn.FlatStyle = FlatStyle.Flat;
            Addbtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Addbtn.ForeColor = Color.Ivory;
            Addbtn.Location = new Point(432, 276);
            Addbtn.Margin = new Padding(3, 4, 3, 4);
            Addbtn.Name = "Addbtn";
            Addbtn.Size = new Size(236, 44);
            Addbtn.TabIndex = 50;
            Addbtn.Text = "Add record";
            Addbtn.UseVisualStyleBackColor = false;
            Addbtn.Click += Addbtn_Click;
            // 
            // editbtn
            // 
            editbtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            editbtn.BackColor = Color.YellowGreen;
            editbtn.FlatAppearance.BorderColor = Color.DarkOliveGreen;
            editbtn.FlatAppearance.BorderSize = 3;
            editbtn.FlatStyle = FlatStyle.Flat;
            editbtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            editbtn.ForeColor = Color.DarkOliveGreen;
            editbtn.Location = new Point(1308, 663);
            editbtn.Margin = new Padding(3, 4, 3, 4);
            editbtn.Name = "editbtn";
            editbtn.Size = new Size(138, 54);
            editbtn.TabIndex = 51;
            editbtn.Text = "Edit";
            editbtn.UseVisualStyleBackColor = false;
            editbtn.Click += editbtn_Click;
            // 
            // EditPanel
            // 
            EditPanel.BackColor = Color.Ivory;
            EditPanel.BorderStyle = BorderStyle.FixedSingle;
            EditPanel.Controls.Add(panel1);
            EditPanel.Controls.Add(Cancelbtn);
            EditPanel.Controls.Add(Applybtn);
            EditPanel.Controls.Add(Returndatepicker);
            EditPanel.Controls.Add(label3);
            EditPanel.Controls.Add(label4);
            EditPanel.Controls.Add(Remarksbox);
            EditPanel.ForeColor = Color.DarkOliveGreen;
            EditPanel.Location = new Point(35, 558);
            EditPanel.Margin = new Padding(3, 4, 3, 4);
            EditPanel.Name = "EditPanel";
            EditPanel.Size = new Size(693, 288);
            EditPanel.TabIndex = 52;
            EditPanel.Paint += EditPanel_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkOliveGreen;
            panel1.Controls.Add(label6);
            panel1.Font = new Font("Segoe UI", 13.8F);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(692, 51);
            panel1.TabIndex = 54;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label6.ForeColor = Color.Ivory;
            label6.Location = new Point(16, 13);
            label6.Name = "label6";
            label6.Size = new Size(322, 25);
            label6.TabIndex = 53;
            label6.Text = "Input return date and remarks";
            // 
            // Cancelbtn
            // 
            Cancelbtn.BackColor = Color.YellowGreen;
            Cancelbtn.FlatAppearance.BorderColor = Color.DarkOliveGreen;
            Cancelbtn.FlatAppearance.BorderSize = 3;
            Cancelbtn.FlatStyle = FlatStyle.Flat;
            Cancelbtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Cancelbtn.ForeColor = Color.DarkOliveGreen;
            Cancelbtn.Location = new Point(433, 216);
            Cancelbtn.Margin = new Padding(3, 4, 3, 4);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(225, 40);
            Cancelbtn.TabIndex = 48;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = false;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Applybtn
            // 
            Applybtn.BackColor = Color.DarkOliveGreen;
            Applybtn.FlatAppearance.BorderSize = 0;
            Applybtn.FlatStyle = FlatStyle.Flat;
            Applybtn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Applybtn.ForeColor = Color.Ivory;
            Applybtn.Location = new Point(181, 216);
            Applybtn.Margin = new Padding(3, 4, 3, 4);
            Applybtn.Name = "Applybtn";
            Applybtn.Size = new Size(226, 40);
            Applybtn.TabIndex = 47;
            Applybtn.Text = "Apply";
            Applybtn.UseVisualStyleBackColor = false;
            Applybtn.Click += Applybtn_Click;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Olive;
            label10.Location = new Point(23, 84);
            label10.Name = "label10";
            label10.Size = new Size(539, 37);
            label10.TabIndex = 61;
            label10.Text = "Track borrowed books and returned items";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Palatino Linotype", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.DarkOliveGreen;
            label9.Location = new Point(13, 15);
            label9.Name = "label9";
            label9.Size = new Size(601, 80);
            label9.TabIndex = 60;
            label9.Text = "Borrows and Returns";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1498, 148);
            pictureBox1.TabIndex = 59;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Ivory;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(Borrowdatepicker);
            panel2.Controls.Add(Studentidnobox);
            panel2.Controls.Add(ISBNbox);
            panel2.Controls.Add(Addbtn);
            panel2.ForeColor = Color.DarkOliveGreen;
            panel2.Location = new Point(34, 186);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(693, 342);
            panel2.TabIndex = 62;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkOliveGreen;
            panel3.Controls.Add(label7);
            panel3.Font = new Font("Segoe UI", 13.8F);
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(692, 51);
            panel3.TabIndex = 54;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label7.ForeColor = Color.Ivory;
            label7.Location = new Point(17, 13);
            label7.Name = "label7";
            label7.Size = new Size(216, 25);
            label7.TabIndex = 54;
            label7.Text = "Add borrow records";
            // 
            // ucBorrows_Returns
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(panel2);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(pictureBox1);
            Controls.Add(EditPanel);
            Controls.Add(editbtn);
            Controls.Add(BorrowRecordView);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucBorrows_Returns";
            Size = new Size(1498, 921);
            Load += ucBorrows_Returns_Load;
            ((System.ComponentModel.ISupportInitialize)BorrowRecordView).EndInit();
            EditPanel.ResumeLayout(false);
            EditPanel.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Remarksbox;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label1;
        private DateTimePicker Borrowdatepicker;
        private DataGridView BorrowRecordView;
        private ComboBox Studentidnobox;
        private ComboBox ISBNbox;
        private Label label3;
        private DateTimePicker Returndatepicker;
        private Button Addbtn;
        private Button editbtn;
        private Panel EditPanel;
        private Button Cancelbtn;
        private Button Applybtn;
        private Label label6;
        private Label label10;
        private Label label9;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label7;
    }
}
