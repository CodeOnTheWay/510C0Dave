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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            // Stop auto-scaling from messing up controls
            this.AutoScaleMode = AutoScaleMode.None;

            // Fix form size and prevent resizing
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;

            // Start in the center of the screen
            this.StartPosition = FormStartPosition.CenterScreen;

            // (Optional) Set DPI mode if using high-resolution displays
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home home = new Home();
            home.Show();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // Extra protection: lock panel position if you used one
            // Example: panel1.Anchor = AnchorStyles.None;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignIn sign = new SignIn();
            sign.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tb_log_MouseClick(object sender, MouseEventArgs e)
        {
            tb_log.Text = "";
        }

        private void tb_pass_MouseClick(object sender, MouseEventArgs e)
        {
            tb_pass.Text = "";
        }
    }
}
