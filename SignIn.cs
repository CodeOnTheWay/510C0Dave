using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Webpage
{
    public partial class SignIn : Form
    {
        public SignIn()
        {
            InitializeComponent();
        }

        private void tb_Home_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
         
        }

        private void tb_username_MouseClick(object sender, MouseEventArgs e)
        {
            tb_username.Text = "";
        }

        private void panel2_MouseClick(object sender, MouseEventArgs e)
        {
           
        }

        private void tb_password_MouseClick(object sender, MouseEventArgs e)
        {
            tb_password.Text = "";
        }

        private void tb_Cpass_MouseClick(object sender, MouseEventArgs e)
        {
            tb_Cpass.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Login Signin = new Login();
            Signin.Show();
        }

        private void tb_password_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
