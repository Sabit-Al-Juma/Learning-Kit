using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class AdminLogin : Form
    {
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void NameText_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void PassText_Click(object sender, EventArgs e)
        {

        }

        private void btnOk_Click(object sender, EventArgs e)
        {


            string name = txtName.Text.Trim();
            string password = txtPassword.Text.Trim();


            if (name == "" || password == "")
            {
                MessageBox.Show("Please enter both Name and Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (name == "admin" && password == "1234")
            {
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            else
            {
                MessageBox.Show("Invalid Name or Password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnbutton1_click(object sender, EventArgs e)

        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            choseOp main = new choseOp();
            main.Show();
            this.Hide();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
