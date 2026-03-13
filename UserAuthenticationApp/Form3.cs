using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UserAuthenticationApp
{
    public partial class DashboardForm : Form
    {
        
        private string _userName;

        
        public DashboardForm(string username)
        {
            InitializeComponent();

            _userName = username; 

            
            lblWelcome.Text = "Welcome, " + username + "!";
            this.Text = "Welcome " + _userName;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
