using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace G5FinalProject
{
    public partial class ucLogin : UserControl
    {
        private Panel panel;
        public DialogResult dialog;
        public ucLogin()
        {
            InitializeComponent();
        }
        public ucLogin(Panel panel)
        {
            InitializeComponent();
            this.panel = panel;
        }


        public void authorize()
        {
            string query = "SELECT COUNT(1) FROM UsersTable WHERE Username = @username AND Password = @password";

            using (SqlConnection conn = new SqlConnection(DBConnection.connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@username", System.Data.SqlDbType.VarChar, 50).Value = Usernamebox.Text;
                    cmd.Parameters.Add("@password", System.Data.SqlDbType.VarChar, 50).Value = Passwordbox.Text;

                    int matchCount = Convert.ToInt32(cmd.ExecuteScalar());

                    if (matchCount > 0)
                    {
                        MessageBox.Show("Login successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Open the main form
                        MainForm mf = new MainForm();
                        // Ensure the whole app closes when MainForm is closed
                        mf.FormClosed += (s, args) => this.FindForm()?.Close();
                        mf.Show();

                        // Hide the login form instead of closing it
                        this.FindForm()?.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Login failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
        }

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            authorize();
            
        }

        private void registerbtn_Click(object sender, EventArgs e)
        {
            LoadControl(panel, new ucRegister(panel));


        }
        private void LoadControl(Panel panel, UserControl control)
        {
            panel.Controls.Clear();

            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control);
            control.BringToFront();
        }
    }
}
