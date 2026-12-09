using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace choseOPtion
{
    public partial class TechnicianRegisterForm : Form
    {
        public TechnicianRegisterForm()
        {
            InitializeComponent();

        }

        private void txtPhone_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void PassText_Click(object sender, EventArgs e)
        {

        }

        private void txtAge_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            string gender = "";

            if (maleText.Checked)
                gender = "Male";
            else if (femaleText.Checked)
                gender = "Female";

            string name = txtName.Text.Trim();
            string technicianId = txtTechnicianID.Text.Trim();
            string ageText = txtAge1.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhnNmbr.Text.Trim();
            string password = passText.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(technicianId) ||
                string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show("Please complete the form.");
                return;
            }

            if (technicianId.Length < 5)
            {
                MessageBox.Show("Technician ID must be at least 5 characters.");
                return;
            }

            int age;
            if (!int.TryParse(ageText, out age))
            {
                MessageBox.Show("Please enter a valid age.");
                return;
            }

            if (age <= 18)
            {
                MessageBox.Show("Your age must be more than 18 years.");
                return;
            }

            if (phone.Length != 11)
            {
                MessageBox.Show("Phone number must be exactly 11 digits.");
                return;
            }

            if (!phone.StartsWith("01"))
            {
                MessageBox.Show("Phone number must start with 01.");
                return;
            }

            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Phone number must contain only digits.");
                    return;
                }
            }

            if (password.Length <= 4)
            {
                MessageBox.Show("Password must be more than 4 characters.");
                return;
            }

            MessageBox.Show("Saved Successfully!");



        }



        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void femaleText_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void maleText_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void TechnicianRegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_Click(object sender, EventArgs e)
        {

        }

        private void cnlbtn_Click(object sender, EventArgs e)
        {


            choseOp choose = new choseOp();
            
            this.Close();


        }
    }
}
