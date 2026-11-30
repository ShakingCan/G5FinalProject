using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

using System.Windows.Forms;

namespace G5FinalProject
{
    public partial class ucRegister : UserControl
    {

        private Panel panel;
        
        public ucRegister()
        {
            InitializeComponent();

        }
        public ucRegister(Panel panel)
        {
            InitializeComponent();
            this.panel = panel;
        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            bool filled = !string.IsNullOrWhiteSpace(Usernamebox.Text) && !string.IsNullOrWhiteSpace(Passwordbox.Text);
            bool valid = Regex.IsMatch(Usernamebox.Text, @"^[a-zA-Z].{6,}$") && Regex.IsMatch(Passwordbox.Text, @"^(?=(?:.*\d){2,})[a-zA-Z].{8,}$"); ;

            if (filled && valid)
            {
                string AddQuery = @"INSERT INTO UsersTable (Username, Password)
                    VALUES (@Username, @Password);";
                using (SqlConnection conn = new SqlConnection(DBConnection.connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(AddQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", Usernamebox.Text);
                        cmd.Parameters.AddWithValue("@Password", Passwordbox.Text);
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                    MessageBox.Show("Register Successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ucLogin ul = new ucLogin(panel);
                    LoadControl(panel, ul);
                }
            }
            else if (!Regex.IsMatch(Usernamebox.Text, @"^[a-zA-Z].{6,}$"))
            {
                MessageBox.Show("Please enter a valid username: \n -At least 6 characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!Regex.IsMatch(Passwordbox.Text, @"^(?=(?:.*\d){2,})[a-zA-Z].{8,}$"))
            {
                MessageBox.Show("Please enter a valid password: \n -At least 8 characters.\n -At least 2 digits.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            ucLogin ul = new ucLogin(panel);

            LoadControl(panel, ul);
        }

        private void LoadControl(Panel panel, UserControl control)
        {
            if (panel == null)
            {
                throw new ArgumentNullException(nameof(panel), "Panel cannot be null when loading a control.");
            }
            panel.Controls.Clear();

            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control);
            control.BringToFront();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ucRegister_Load(object sender, EventArgs e)
        {
            ucLogin ul = new ucLogin(panel);
        }
    }
}
