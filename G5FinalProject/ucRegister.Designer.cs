namespace G5FinalProject
{
    partial class ucRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucRegister));
            panel1 = new Panel();
            label4 = new Label();
            loginbtn = new Button();
            Usernamebox = new TextBox();
            Passwordbox = new TextBox();
            registerbtn = new Button();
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
            panel1.Controls.Add(loginbtn);
            panel1.Controls.Add(Usernamebox);
            panel1.Controls.Add(Passwordbox);
            panel1.Controls.Add(registerbtn);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(286, 437);
            panel1.TabIndex = 8;
            panel1.Paint += panel1_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Palatino Linotype", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Olive;
            label4.Location = new Point(23, 151);
            label4.Name = "label4";
            label4.Size = new Size(246, 41);
            label4.TabIndex = 8;
            label4.Text = "Register to LMS.";
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.Transparent;
            loginbtn.FlatAppearance.BorderSize = 0;
            loginbtn.FlatStyle = FlatStyle.Flat;
            loginbtn.Font = new Font("Segoe UI", 8F);
            loginbtn.ForeColor = Color.DarkGoldenrod;
            loginbtn.Location = new Point(47, 366);
            loginbtn.Margin = new Padding(3, 4, 3, 4);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(195, 31);
            loginbtn.TabIndex = 6;
            loginbtn.Text = "I already have an account";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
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
            // registerbtn
            // 
            registerbtn.BackColor = Color.MintCream;
            registerbtn.FlatAppearance.BorderColor = Color.Olive;
            registerbtn.FlatAppearance.BorderSize = 2;
            registerbtn.FlatStyle = FlatStyle.Flat;
            registerbtn.Font = new Font("Palatino Linotype", 11F, FontStyle.Bold);
            registerbtn.ForeColor = Color.Olive;
            registerbtn.Location = new Point(80, 311);
            registerbtn.Margin = new Padding(3, 4, 3, 4);
            registerbtn.Name = "registerbtn";
            registerbtn.Size = new Size(126, 47);
            registerbtn.TabIndex = 4;
            registerbtn.Text = "Register";
            registerbtn.UseVisualStyleBackColor = false;
            registerbtn.Click += Registerbtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(62, 6);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 159);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // ucRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucRegister";
            Size = new Size(286, 437);
            Load += ucRegister_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label4;
        private Button loginbtn;
        private TextBox Usernamebox;
        private TextBox Passwordbox;
        private Button registerbtn;
        private PictureBox pictureBox1;
    }
}
