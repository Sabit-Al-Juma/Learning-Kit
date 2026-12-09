namespace choseOPtion
{
    public partial class choseOp : Form
    {
        public choseOp()
        {
            InitializeComponent();
        }

        private void Exit_Click(object sender, EventArgs e)
        {

        }

        private void adminText_Click(object sender, EventArgs e)
        {
            AdminLogin admin = new AdminLogin();
            admin.Show();
            this.Hide();
        }

        private void technicianText_Click(object sender, EventArgs e)
        {
            TechnicianRegisterForm frm = new TechnicianRegisterForm();
            frm.FormClosed += (s, args) => this.Show();
            frm.Show();
            this.Hide();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clientText_Click(object sender, EventArgs e)
        {

            ClientForm frm = new ClientForm();
            frm.FormClosed += (s, args) => this.Show();
            frm.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void choseOp_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}

