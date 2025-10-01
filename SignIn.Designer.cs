namespace Webpage
{
    partial class SignIn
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tb_Home = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tb_username = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tb_password = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tb_Cpass = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tb_Home
            // 
            this.tb_Home.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.tb_Home.BackColor = System.Drawing.Color.Black;
            this.tb_Home.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.tb_Home.ForeColor = System.Drawing.Color.White;
            this.tb_Home.Location = new System.Drawing.Point(12, 22);
            this.tb_Home.Name = "tb_Home";
            this.tb_Home.Size = new System.Drawing.Size(194, 52);
            this.tb_Home.TabIndex = 9;
            this.tb_Home.Text = "←";
            this.tb_Home.UseVisualStyleBackColor = false;
            this.tb_Home.Click += new System.EventHandler(this.tb_Home_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(716, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 44);
            this.label1.TabIndex = 10;
            this.label1.Text = "LogIn";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tb_username);
            this.panel1.Location = new System.Drawing.Point(606, 210);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(392, 54);
            this.panel1.TabIndex = 11;
            // 
            // tb_username
            // 
            this.tb_username.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_username.Location = new System.Drawing.Point(24, 14);
            this.tb_username.Name = "tb_username";
            this.tb_username.Size = new System.Drawing.Size(336, 28);
            this.tb_username.TabIndex = 0;
            this.tb_username.Text = "UserName";
            this.tb_username.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tb_username_MouseClick);
            this.tb_username.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tb_password);
            this.panel2.Location = new System.Drawing.Point(606, 301);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(392, 53);
            this.panel2.TabIndex = 12;
            this.panel2.MouseClick += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseClick);
            // 
            // tb_password
            // 
            this.tb_password.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_password.Location = new System.Drawing.Point(24, 13);
            this.tb_password.Name = "tb_password";
            this.tb_password.Size = new System.Drawing.Size(336, 28);
            this.tb_password.TabIndex = 1;
            this.tb_password.Text = "Password";
            this.tb_password.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tb_password_MouseClick);
            this.tb_password.TextChanged += new System.EventHandler(this.tb_password_TextChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.tb_Cpass);
            this.panel3.Location = new System.Drawing.Point(606, 384);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(392, 56);
            this.panel3.TabIndex = 12;
            // 
            // tb_Cpass
            // 
            this.tb_Cpass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tb_Cpass.Location = new System.Drawing.Point(24, 15);
            this.tb_Cpass.Name = "tb_Cpass";
            this.tb_Cpass.Size = new System.Drawing.Size(336, 28);
            this.tb_Cpass.TabIndex = 2;
            this.tb_Cpass.Text = "Confirm password";
            this.tb_Cpass.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tb_Cpass_MouseClick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(689, 496);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(179, 44);
            this.button1.TabIndex = 13;
            this.button1.Text = "Sign In";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(601, 453);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(286, 29);
            this.label2.TabIndex = 15;
            this.label2.Text = "Have already an account?";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.Transparent;
            this.linkLabel1.Location = new System.Drawing.Point(893, 453);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(73, 29);
            this.linkLabel1.TabIndex = 16;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Login";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // SignIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Webpage.Properties.Resources.SignIn_form;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1172, 721);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_Home);
            this.Name = "SignIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FutureFlow_Ai";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button tb_Home;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tb_username;
        private System.Windows.Forms.TextBox tb_password;
        private System.Windows.Forms.TextBox tb_Cpass;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}