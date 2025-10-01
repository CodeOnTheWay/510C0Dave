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
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
        }

        private void tb_Home_Click(object sender, EventArgs e)
        {
            this.Hide();
            Home Login = new Home();
            Login.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://www.canva.com/",
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://chatgpt.com/",
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://www.youtube.com/",
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }
    }
}
