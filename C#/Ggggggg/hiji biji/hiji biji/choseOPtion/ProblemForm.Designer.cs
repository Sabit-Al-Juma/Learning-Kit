namespace choseOPtion
{
    partial class ClientForm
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
            label1 = new Label();
            txtUsername = new Label();
            textBox1 = new TextBox();
            txtIssue1 = new Label();
            txtIssue = new TextBox();
            txtPhNmbr = new Label();
            txtphone = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtAddress = new TextBox();
            cnlbtn = new Button();
            btnSave = new Button();
            lblBilling = new Label();
            radioCashOnDelivery = new RadioButton();
            radioOnlineTransaction = new RadioButton();
            lblOfferedBill = new Label();
            txtOfferedBill = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(634, 54);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(241, 54);
            label1.TabIndex = 0;
            label1.Text = "Client Form";
            label1.Click += label1_Click;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.AutoSize = true;
            txtUsername.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(424, 183);
            txtUsername.Margin = new Padding(4, 0, 4, 0);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(85, 32);
            txtUsername.TabIndex = 1;
            txtUsername.Text = "Name:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(546, 186);
            textBox1.Margin = new Padding(4, 5, 4, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(303, 31);
            textBox1.TabIndex = 2;
            // 
            // txtIssue1
            // 
            txtIssue1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtIssue1.AutoSize = true;
            txtIssue1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtIssue1.Location = new Point(398, 265);
            txtIssue1.Margin = new Padding(4, 0, 4, 0);
            txtIssue1.Name = "txtIssue1";
            txtIssue1.Size = new Size(111, 32);
            txtIssue1.TabIndex = 3;
            txtIssue1.Text = "Problem:";
            // 
            // txtIssue
            // 
            txtIssue.Location = new Point(546, 268);
            txtIssue.Margin = new Padding(4, 5, 4, 5);
            txtIssue.Name = "txtIssue";
            txtIssue.Size = new Size(303, 31);
            txtIssue.TabIndex = 4;
            // 
            // txtPhNmbr
            // 
            txtPhNmbr.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPhNmbr.AutoSize = true;
            txtPhNmbr.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPhNmbr.Location = new Point(428, 354);
            txtPhNmbr.Margin = new Padding(4, 0, 4, 0);
            txtPhNmbr.Name = "txtPhNmbr";
            txtPhNmbr.Size = new Size(89, 32);
            txtPhNmbr.TabIndex = 5;
            txtPhNmbr.Text = "Phone:";
            txtPhNmbr.Click += txtPhNmbr_Click;
            // 
            // txtphone
            // 
            txtphone.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtphone.Location = new Point(546, 354);
            txtphone.Margin = new Padding(4, 5, 4, 5);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(303, 31);
            txtphone.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(262, 421);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(0, 32);
            label2.TabIndex = 7;
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(403, 444);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(106, 32);
            label3.TabIndex = 9;
            label3.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtAddress.Location = new Point(546, 444);
            txtAddress.Margin = new Padding(4, 5, 4, 5);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(303, 31);
            txtAddress.TabIndex = 10;
            // 
            // cnlbtn
            // 
            cnlbtn.Location = new Point(235, 778);
            cnlbtn.Margin = new Padding(4, 5, 4, 5);
            cnlbtn.MinimumSize = new Size(107, 38);
            cnlbtn.Name = "cnlbtn";
            cnlbtn.Size = new Size(107, 38);
            cnlbtn.TabIndex = 17;
            cnlbtn.Text = "Cancel";
            cnlbtn.UseVisualStyleBackColor = true;
            cnlbtn.Click += cnlbtn_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(879, 778);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.MinimumSize = new Size(107, 38);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 38);
            btnSave.TabIndex = 18;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // lblBilling
            // 
            lblBilling.AutoSize = true;
            lblBilling.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBilling.Location = new Point(262, 648);
            lblBilling.Name = "lblBilling";
            lblBilling.Size = new Size(169, 32);
            lblBilling.TabIndex = 12;
            lblBilling.Text = "Billing Option:";
            // 
            // radioCashOnDelivery
            // 
            radioCashOnDelivery.AutoSize = true;
            radioCashOnDelivery.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioCashOnDelivery.Location = new Point(574, 648);
            radioCashOnDelivery.Name = "radioCashOnDelivery";
            radioCashOnDelivery.Size = new Size(200, 34);
            radioCashOnDelivery.TabIndex = 13;
            radioCashOnDelivery.Text = "Cash on Delivery";
            radioCashOnDelivery.UseVisualStyleBackColor = true;
            radioCashOnDelivery.CheckedChanged += radioCashOnDelivery_CheckedChanged;
            // 
            // radioOnlineTransaction
            // 
            radioOnlineTransaction.AutoSize = true;
            radioOnlineTransaction.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radioOnlineTransaction.Location = new Point(838, 657);
            radioOnlineTransaction.Name = "radioOnlineTransaction";
            radioOnlineTransaction.Size = new Size(215, 34);
            radioOnlineTransaction.TabIndex = 14;
            radioOnlineTransaction.Text = "Online Transaction";
            radioOnlineTransaction.UseVisualStyleBackColor = true;
            // 
            // lblOfferedBill
            // 
            lblOfferedBill.AutoSize = true;
            lblOfferedBill.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOfferedBill.Location = new Point(257, 544);
            lblOfferedBill.Name = "lblOfferedBill";
            lblOfferedBill.Size = new Size(283, 32);
            lblOfferedBill.TabIndex = 15;
            lblOfferedBill.Text = "Offered Bill Amount (tk):";
            // 
            // txtOfferedBill
            // 
            txtOfferedBill.Location = new Point(546, 547);
            txtOfferedBill.Name = "txtOfferedBill";
            txtOfferedBill.Size = new Size(303, 31);
            txtOfferedBill.TabIndex = 16;
            txtOfferedBill.KeyPress += txtOfferedBill_KeyPress;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1912, 975);
            Controls.Add(btnSave);
            Controls.Add(cnlbtn);
            Controls.Add(txtOfferedBill);
            Controls.Add(lblOfferedBill);
            Controls.Add(radioOnlineTransaction);
            Controls.Add(radioCashOnDelivery);
            Controls.Add(lblBilling);
            Controls.Add(txtAddress);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtphone);
            Controls.Add(txtPhNmbr);
            Controls.Add(txtIssue);
            Controls.Add(txtIssue1);
            Controls.Add(textBox1);
            Controls.Add(txtUsername);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ClientForm";
            Text = "Client Form";
            Load += ClientForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label txtUsername;
        private TextBox textBox1;
        private Label txtIssue1;
        private TextBox txtIssue;
        private Label txtPhNmbr;
        private TextBox txtphone;
        private Label label2;
        private Label label3;
        private TextBox txtAddress;
        private Button cnlbtn;
        private Button btnSave;
        private Label lblBilling;
        private RadioButton radioCashOnDelivery;
        private RadioButton radioOnlineTransaction;
        private Label lblOfferedBill;
        private TextBox txtOfferedBill;
    }
}
