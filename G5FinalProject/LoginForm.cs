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
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
        }
 

        private void LoadControl(UserControl control)
        {
            UCPanel.Controls.Clear();

            control.Dock = DockStyle.Fill;
            UCPanel.Controls.Add(control);
            control.BringToFront();
        }
   
        private void LoginForm_Load(object sender, EventArgs e)
        {
            ucLogin ul = new ucLogin(UCPanel);
            LoadControl(ul);
       

        }
    }
}
