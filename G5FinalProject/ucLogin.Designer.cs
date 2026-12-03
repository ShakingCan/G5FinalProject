namespace G5FinalProject
{
    partial class ucLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucLogin));
            panel1 = new Panel();
            label4 = new Label();
            registerbtn = new Button();
            Usernamebox = new TextBox();
            Passwordbox = new TextBox();
            Loginbtn = new Button();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MintCream;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(registerbtn);
            panel1.Controls.Add(Usernamebox);
            panel1.Controls.Add(Passwordbox);
            panel1.Controls.Add(Loginbtn);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(286, 437);
            panel1.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Olive;
            label4.Location = new Point(32, 153);
            label4.Name = "label4";
            label4.Size = new Size(222, 41);
            label4.TabIndex = 8;
            label4.Text = "Log in to LMS.";
            // 
            // registerbtn
            // 
            registerbtn.BackColor = Color.Transparent;
            registerbtn.FlatAppearance.BorderSize = 0;
            registerbtn.FlatStyle = FlatStyle.Flat;
            registerbtn.Font = new Font("Segoe UI", 8F);
            registerbtn.ForeColor = Color.DarkGoldenrod;
            registerbtn.Location = new Point(63, 365);
            registerbtn.Margin = new Padding(3, 4, 3, 4);
            registerbtn.Name = "registerbtn";
            registerbtn.Size = new Size(162, 31);
            registerbtn.TabIndex = 6;
            registerbtn.Text = "I don't have an account";
            registerbtn.UseVisualStyleBackColor = false;
            registerbtn.Click += registerbtn_Click;
            // 
            // Usernamebox
            // 
            Usernamebox.BackColor = Color.Honeydew;
            Usernamebox.BorderStyle = BorderStyle.FixedSingle;
            Usernamebox.Font = new Font("Segoe UI", 10F);
            Usernamebox.Location = new Point(53, 209);
            Usernamebox.Margin = new Padding(3, 4, 3, 4);
            Usernamebox.Name = "Usernamebox";
            Usernamebox.Size = new Size(179, 30);
            Usernamebox.TabIndex = 0;
            Usernamebox.Text = "Username...";
            // 
            // Passwordbox
            // 
            Passwordbox.BackColor = Color.Honeydew;
            Passwordbox.BorderStyle = BorderStyle.FixedSingle;
            Passwordbox.Font = new Font("Segoe UI", 10F);
            Passwordbox.Location = new Point(53, 256);
            Passwordbox.Margin = new Padding(3, 4, 3, 4);
            Passwordbox.Name = "Passwordbox";
            Passwordbox.Size = new Size(179, 30);
            Passwordbox.TabIndex = 2;
            Passwordbox.Text = "Password...";
            // 
            // Loginbtn
            // 
            Loginbtn.BackColor = Color.MintCream;
            Loginbtn.FlatAppearance.BorderColor = Color.Olive;
            Loginbtn.FlatAppearance.BorderSize = 2;
            Loginbtn.FlatStyle = FlatStyle.Flat;
            Loginbtn.Font = new Font("Palatino Linotype", 11F, FontStyle.Bold);
            Loginbtn.ForeColor = Color.Olive;
            Loginbtn.Location = new Point(80, 311);
            Loginbtn.Margin = new Padding(3, 4, 3, 4);
            Loginbtn.Name = "Loginbtn";
            Loginbtn.Size = new Size(126, 47);
            Loginbtn.TabIndex = 4;
            Loginbtn.Text = "Log in";
            Loginbtn.UseVisualStyleBackColor = false;
            Loginbtn.Click += Loginbtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(63, 4);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 159);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // ucLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucLogin";
            Size = new Size(286, 437);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label4;
        private Button registerbtn;
        private TextBox Usernamebox;
        private TextBox Passwordbox;
        private Button Loginbtn;
        private PictureBox pictureBox1;
    }
}
