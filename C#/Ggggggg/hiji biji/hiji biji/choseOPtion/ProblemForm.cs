using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace choseOPtion
{
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }

        private void txtPhNmbr_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // FIXED: Use correct control names
            string username = textBox1.Text.Trim();      // textBox1 is the username TextBox
            string issue = txtIssue.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtphone.Text.Trim();
            string billing = "";
            string offeredBillText = txtOfferedBill.Text.Trim();

            if (radioCashOnDelivery.Checked)
                billing = "Cash on Delivery";
            else if (radioOnlineTransaction.Checked)
                billing = "Online Transaction";

            // Empty check
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(issue) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(billing) ||
                string.IsNullOrWhiteSpace(offeredBillText))
            {
                MessageBox.Show("Please complete the form.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Username only letters and spaces
            bool valid = true;
            for (int i = 0; i < username.Length; i++)
            {
                if (!char.IsLetter(username[i]) && username[i] != ' ')
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
            {
                MessageBox.Show("Username must contain only letters and spaces.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Phone validation (11 digits, starts with 01)
            if (phone.Length != 11)
            {
                MessageBox.Show("Phone number must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!phone.StartsWith("01"))
            {
                MessageBox.Show("Phone number must start with 01.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Phone must contain only digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Offered bill amount must be a valid integer
            if (!int.TryParse(offeredBillText, out int offeredBill))
            {
                MessageBox.Show("Offered Bill Amount must be a whole number (integer).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if offered bill is positive
            if (offeredBill <= 0)
            {
                MessageBox.Show("Offered Bill Amount must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Success
            MessageBox.Show("Client form submitted successfully!\n\n" +
                $"Name: {username}\n" +
                $"Problem: {issue}\n" +
                $"Phone: {phone}\n" +
                $"Address: {address}\n" +
                $"Billing: {billing}\n" +
                $"Amount: {offeredBill} TK",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cnlbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtOfferedBill_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void radioCashOnDelivery_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ClientForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}