namespace G5FinalProject
{
    partial class ucDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucDashboard));
            label1 = new Label();
            panel1 = new Panel();
            Totalbookscountlbl = new Label();
            panel2 = new Panel();
            Recentbooklist = new DataGridView();
            recentlyaddedcount = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label10 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Recentbooklist).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.ForeColor = Color.Ivory;
            label1.Location = new Point(203, 17);
            label1.Name = "label1";
            label1.Size = new Size(257, 31);
            label1.TabIndex = 0;
            label1.Text = "Total number of books";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Ivory;
            panel1.Controls.Add(Totalbookscountlbl);
            panel1.Location = new Point(761, 180);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(691, 360);
            panel1.TabIndex = 1;
            // 
            // Totalbookscountlbl
            // 
            Totalbookscountlbl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Totalbookscountlbl.AutoSize = true;
            Totalbookscountlbl.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Totalbookscountlbl.ForeColor = Color.DarkOliveGreen;
            Totalbookscountlbl.Location = new Point(319, 169);
            Totalbookscountlbl.Name = "Totalbookscountlbl";
            Totalbookscountlbl.Size = new Size(54, 62);
            Totalbookscountlbl.TabIndex = 1;
            Totalbookscountlbl.Text = "0";
            Totalbookscountlbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Ivory;
            panel2.Controls.Add(Recentbooklist);
            panel2.Location = new Point(24, 180);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(700, 360);
            panel2.TabIndex = 2;
            // 
            // Recentbooklist
            // 
            Recentbooklist.BackgroundColor = Color.WhiteSmoke;
            Recentbooklist.BorderStyle = BorderStyle.None;
            Recentbooklist.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;
            Recentbooklist.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.DarkOliveGreen;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            Recentbooklist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            Recentbooklist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            Recentbooklist.DefaultCellStyle = dataGridViewCellStyle2;
            Recentbooklist.EnableHeadersVisualStyles = false;
            Recentbooklist.GridColor = Color.Ivory;
            Recentbooklist.Location = new Point(0, 65);
            Recentbooklist.Margin = new Padding(3, 4, 3, 4);
            Recentbooklist.Name = "Recentbooklist";
            Recentbooklist.RowHeadersVisible = false;
            Recentbooklist.RowHeadersWidth = 51;
            Recentbooklist.ShowCellErrors = false;
            Recentbooklist.Size = new Size(700, 295);
            Recentbooklist.TabIndex = 2;
            // 
            // recentlyaddedcount
            // 
            recentlyaddedcount.AutoSize = true;
            recentlyaddedcount.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            recentlyaddedcount.ForeColor = Color.Ivory;
            recentlyaddedcount.Location = new Point(606, 17);
            recentlyaddedcount.Name = "recentlyaddedcount";
            recentlyaddedcount.Size = new Size(79, 31);
            recentlyaddedcount.TabIndex = 1;
            recentlyaddedcount.Text = "Count";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Ivory;
            label3.Location = new Point(18, 17);
            label3.Name = "label3";
            label3.Size = new Size(248, 31);
            label3.TabIndex = 0;
            label3.Text = "Recently added books";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1486, 148);
            pictureBox1.TabIndex = 61;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Beige;
            label4.Font = new Font("Palatino Linotype", 36F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.DarkOliveGreen;
            label4.Location = new Point(24, 19);
            label4.Name = "label4";
            label4.Size = new Size(328, 80);
            label4.TabIndex = 62;
            label4.Text = "Dashboard";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.BackColor = Color.Beige;
            label10.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Olive;
            label10.Location = new Point(36, 88);
            label10.Name = "label10";
            label10.Size = new Size(509, 37);
            label10.TabIndex = 63;
            label10.Text = "Stay updated with your library records";
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkOliveGreen;
            panel3.Controls.Add(label3);
            panel3.Controls.Add(recentlyaddedcount);
            panel3.Location = new Point(24, 180);
            panel3.Name = "panel3";
            panel3.Size = new Size(700, 67);
            panel3.TabIndex = 35;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.DarkOliveGreen;
            panel4.Controls.Add(label1);
            panel4.Location = new Point(761, 180);
            panel4.Name = "panel4";
            panel4.Size = new Size(691, 67);
            panel4.TabIndex = 36;
            // 
            // ucDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(label10);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucDashboard";
            Size = new Size(1486, 815);
            Load += ucDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Recentbooklist).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label Totalbookscountlbl;
        private Panel panel2;
        private Label recentlyaddedcount;
        private Label label3;
        private DataGridView Recentbooklist;
        private PictureBox pictureBox1;
        private Label label4;
        private Label label10;
        private Panel panel3;
        private Panel panel4;
    }
}
