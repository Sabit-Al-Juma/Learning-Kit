using System;
using System.Windows.Forms;

namespace Final_Lab_1
{
    public partial class welcome : Form
    {
        public welcome()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        // OK Button
        private void button1_Click(object sender, EventArgs e)
        {
            string firstName1 = firstName.Text;
            string lastName1 = lastName.Text;

            MessageBox.Show("Hello " + firstName1 + " " + lastName1 + "!");
        }

        // Cancel Button
        private void button2_Click(object sender, EventArgs e)
        {
            firstName.Clear();
            lastName.Clear();
        }

        private void lastName_Click(object sender, EventArgs e)
        {

        }
    }
}
