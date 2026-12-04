namespace G5FinalProject
{
    partial class ucCategories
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucCategories));
            Categorydescriptionbox = new TextBox();
            Categorynamebox = new TextBox();
            label3 = new Label();
            label2 = new Label();
            add_btn = new Button();
            category_data = new DataGridView();
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            label10 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)category_data).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // Categorydescriptionbox
            // 
            Categorydescriptionbox.Font = new Font("Segoe UI", 13.8F);
            Categorydescriptionbox.Location = new Point(288, 141);
            Categorydescriptionbox.Margin = new Padding(3, 4, 3, 4);
            Categorydescriptionbox.Multiline = true;
            Categorydescriptionbox.Name = "Categorydescriptionbox";
            Categorydescriptionbox.Size = new Size(381, 172);
            Categorydescriptionbox.TabIndex = 32;
            // 
            // Categorynamebox
            // 
            Categorynamebox.Font = new Font("Segoe UI", 13.8F);
            Categorynamebox.Location = new Point(288, 86);
            Categorynamebox.Margin = new Padding(3, 4, 3, 4);
            Categorynamebox.Name = "Categorynamebox";
            Categorynamebox.Size = new Size(381, 38);
            Categorynamebox.TabIndex = 31;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label3.ForeColor = Color.DarkOliveGreen;
            label3.Location = new Point(17, 144);
            label3.Name = "label3";
            label3.Size = new Size(244, 31);
            label3.TabIndex = 29;
            label3.Text = "Category description:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label2.ForeColor = Color.DarkOliveGreen;
            label2.Location = new Point(17, 93);
            label2.Name = "label2";
            label2.Size = new Size(182, 31);
            label2.TabIndex = 28;
            label2.Text = "Category name:";
            // 
            // add_btn
            // 
            add_btn.BackColor = Color.DarkOliveGreen;
            add_btn.FlatAppearance.BorderSize = 0;
            add_btn.FlatStyle = FlatStyle.Flat;
            add_btn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            add_btn.ForeColor = Color.Ivory;
            add_btn.Location = new Point(486, 337);
            add_btn.Margin = new Padding(3, 4, 3, 4);
            add_btn.Name = "add_btn";
            add_btn.Size = new Size(183, 37);
            add_btn.TabIndex = 33;
            add_btn.Text = "Add";
            add_btn.UseVisualStyleBackColor = false;
            add_btn.Click += add_btn_Click;
            // 
            // category_data
            // 
            category_data.AllowUserToAddRows = false;
            category_data.AllowUserToDeleteRows = false;
            category_data.AllowUserToResizeColumns = false;
            category_data.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            category_data.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            category_data.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            category_data.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            category_data.BackgroundColor = Color.Ivory;
            category_data.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            category_data.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Palatino Linotype", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.DarkOliveGreen;
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.DarkOliveGreen;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            category_data.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            category_data.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.DarkOliveGreen;
            dataGridViewCellStyle3.SelectionBackColor = Color.White;
            dataGridViewCellStyle3.SelectionForeColor = Color.DarkOliveGreen;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            category_data.DefaultCellStyle = dataGridViewCellStyle3;
            category_data.EnableHeadersVisualStyles = false;
            category_data.GridColor = Color.WhiteSmoke;
            category_data.Location = new Point(0, 67);
            category_data.Margin = new Padding(3, 4, 3, 4);
            category_data.MultiSelect = false;
            category_data.Name = "category_data";
            category_data.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.ControlDark;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Ivory;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            category_data.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            category_data.RowHeadersVisible = false;
            category_data.RowHeadersWidth = 51;
            category_data.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle5.BackColor = Color.White;
            category_data.RowsDefaultCellStyle = dataGridViewCellStyle5;
            category_data.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            category_data.ShowCellErrors = false;
            category_data.ShowCellToolTips = false;
            category_data.ShowEditingIcon = false;
            category_data.ShowRowErrors = false;
            category_data.Size = new Size(694, 403);
            category_data.TabIndex = 50;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Ivory;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Categorydescriptionbox);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(add_btn);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Categorynamebox);
            panel1.ForeColor = Color.DarkOliveGreen;
            panel1.Location = new Point(35, 175);
            panel1.Name = "panel1";
            panel1.Size = new Size(692, 401);
            panel1.TabIndex = 51;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkOliveGreen;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(690, 67);
            panel2.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label1.ForeColor = Color.Ivory;
            label1.Location = new Point(18, 18);
            label1.Name = "label1";
            label1.Size = new Size(161, 31);
            label1.TabIndex = 30;
            label1.Text = "Add Category";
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
            pictureBox1.Size = new Size(1487, 148);
            pictureBox1.TabIndex = 60;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Beige;
            label4.Font = new Font("Palatino Linotype", 36F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.DarkOliveGreen;
            label4.Location = new Point(19, 14);
            label4.Name = "label4";
            label4.Size = new Size(318, 80);
            label4.TabIndex = 61;
            label4.Text = "Categories";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.BackColor = Color.Beige;
            label10.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Olive;
            label10.Location = new Point(35, 85);
            label10.Name = "label10";
            label10.Size = new Size(230, 37);
            label10.TabIndex = 62;
            label10.Text = "Create categories";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Ivory;
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(category_data);
            panel3.Location = new Point(760, 176);
            panel3.Name = "panel3";
            panel3.Size = new Size(694, 471);
            panel3.TabIndex = 63;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkOliveGreen;
            panel4.Controls.Add(label5);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(694, 67);
            panel4.TabIndex = 35;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            label5.ForeColor = Color.Ivory;
            label5.Location = new Point(18, 18);
            label5.Name = "label5";
            label5.Size = new Size(155, 31);
            label5.TabIndex = 30;
            label5.Text = "Category List";
            // 
            // ucCategories
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            Controls.Add(panel3);
            Controls.Add(label4);
            Controls.Add(label10);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucCategories";
            Size = new Size(1487, 845);
            ((System.ComponentModel.ISupportInitialize)category_data).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Categorydescriptionbox;
        private TextBox Categorynamebox;
        private Label label3;
        private Label label2;
        private Button add_btn;
        private DataGridView category_data;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label1;
        private Label label4;
        private Label label10;
        private Panel panel3;
        private Panel panel4;
        private Label label5;
    }
}
