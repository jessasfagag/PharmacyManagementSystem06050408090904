using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class SIGN_IN : Form
    {
        public SIGN_IN()
        {
            InitializeComponent();
        }

        

        private void emailLabel_Click(object sender, EventArgs e)
        {

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string email = emailTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            // Example credentials (pwede later i-connect sa DB)
            string correctEmail = "admin@example.com";
            string correctPassword = "123456";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your email and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (email == correctEmail && password == correctPassword)
            {
                // Successful login
                this.DialogResult = DialogResult.OK; // very important!
                this.Close(); // isara ang login form
            }
            else
            {
                MessageBox.Show("Invalid email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MainForm main = new MainForm();
            main.Show();
            this.Close(); // isasara ang kasalukuyang form
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm main = new MainForm(); // gumawa ng instance ng MainForm
            main.Show();                    // ipakita ang MainForm
           
        }
    }
}
