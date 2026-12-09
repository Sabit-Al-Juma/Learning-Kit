namespace choseOPtion
{
    partial class TechnicianRegisterForm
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
            txtName = new Label();
            txtTechnicianID = new Label();
            txtGender = new Label();
            txtAge = new Label();
            txtEmail = new Label();
            txtPhoneNumber1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox5 = new TextBox();
            txtPhnNmbr = new TextBox();
            btnSave = new Button();
            cnlbtn = new Button();
            passText = new Label();
            textBox7 = new TextBox();
            maleText = new RadioButton();
            femaleText = new RadioButton();
            txtAge1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(299, 52);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(489, 45);
            label1.TabIndex = 0;
            label1.Text = "Create Your Technician Account";
            label1.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtName.AutoSize = true;
            txtName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtName.Location = new Point(297, 130);
            txtName.Margin = new Padding(4, 0, 4, 0);
            txtName.MinimumSize = new Size(179, 35);
            txtName.Name = "txtName";
            txtName.Size = new Size(179, 35);
            txtName.TabIndex = 1;
            txtName.Text = "Username:";
            txtName.Click += txtName_Click;
            // 
            // txtTechnicianID
            // 
            txtTechnicianID.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtTechnicianID.AutoSize = true;
            txtTechnicianID.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTechnicianID.Location = new Point(297, 188);
            txtTechnicianID.Margin = new Padding(4, 0, 4, 0);
            txtTechnicianID.MinimumSize = new Size(179, 35);
            txtTechnicianID.Name = "txtTechnicianID";
            txtTechnicianID.Size = new Size(179, 35);
            txtTechnicianID.TabIndex = 2;
            txtTechnicianID.Text = "Technician ID:";
            // 
            // txtGender
            // 
            txtGender.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtGender.AutoSize = true;
            txtGender.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtGender.Location = new Point(297, 247);
            txtGender.Margin = new Padding(4, 0, 4, 0);
            txtGender.MinimumSize = new Size(179, 35);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(179, 35);
            txtGender.TabIndex = 3;
            txtGender.Text = "Gender:";
            // 
            // txtAge
            // 
            txtAge.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtAge.AutoSize = true;
            txtAge.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(297, 302);
            txtAge.Margin = new Padding(4, 0, 4, 0);
            txtAge.MinimumSize = new Size(179, 35);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(179, 35);
            txtAge.TabIndex = 4;
            txtAge.Text = "Age:";
            txtAge.Click += txtAge_Click;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.AutoSize = true;
            txtEmail.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(297, 363);
            txtEmail.Margin = new Padding(4, 0, 4, 0);
            txtEmail.MinimumSize = new Size(179, 35);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(179, 35);
            txtEmail.TabIndex = 5;
            txtEmail.Text = "Email:";
            // 
            // txtPhoneNumber1
            // 
            txtPhoneNumber1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPhoneNumber1.AutoSize = true;
            txtPhoneNumber1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPhoneNumber1.Location = new Point(299, 425);
            txtPhoneNumber1.Margin = new Padding(4, 0, 4, 0);
            txtPhoneNumber1.MinimumSize = new Size(179, 35);
            txtPhoneNumber1.Name = "txtPhoneNumber1";
            txtPhoneNumber1.Size = new Size(186, 35);
            txtPhoneNumber1.TabIndex = 6;
            txtPhoneNumber1.Text = "Phone Number:";
            txtPhoneNumber1.Click += txtPhone_Click;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBox1.Location = new Point(483, 133);
            textBox1.Margin = new Padding(4, 5, 4, 5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(365, 31);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBox2.Location = new Point(483, 192);
            textBox2.Margin = new Padding(4, 5, 4, 5);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(365, 31);
            textBox2.TabIndex = 8;
            // 
            // textBox5
            // 
            textBox5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBox5.Location = new Point(483, 367);
            textBox5.Margin = new Padding(4, 5, 4, 5);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(365, 31);
            textBox5.TabIndex = 11;
            // 
            // txtPhnNmbr
            // 
            txtPhnNmbr.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtPhnNmbr.Location = new Point(483, 428);
            txtPhnNmbr.Margin = new Padding(4, 5, 4, 5);
            txtPhnNmbr.Name = "txtPhnNmbr";
            txtPhnNmbr.Size = new Size(365, 31);
            txtPhnNmbr.TabIndex = 12;
            txtPhnNmbr.TextChanged += textBox6_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnSave.Location = new Point(743, 567);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.MaximumSize = new Size(107, 38);
            btnSave.MinimumSize = new Size(107, 38);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(107, 38);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cnlbtn
            // 
            cnlbtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            cnlbtn.Location = new Point(299, 567);
            cnlbtn.Margin = new Padding(4, 5, 4, 5);
            cnlbtn.MaximumSize = new Size(107, 38);
            cnlbtn.MinimumSize = new Size(107, 38);
            cnlbtn.Name = "cnlbtn";
            cnlbtn.Size = new Size(107, 38);
            cnlbtn.TabIndex = 14;
            cnlbtn.Text = "Cancel";
            cnlbtn.UseVisualStyleBackColor = true;
            cnlbtn.Click += cnlbtn_Click;
            // 
            // passText
            // 
            passText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            passText.AutoSize = true;
            passText.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            passText.Location = new Point(299, 492);
            passText.Margin = new Padding(4, 0, 4, 0);
            passText.MinimumSize = new Size(179, 35);
            passText.Name = "passText";
            passText.Size = new Size(179, 35);
            passText.TabIndex = 15;
            passText.Text = "Password:";
            passText.Click += PassText_Click;
            // 
            // textBox7
            // 
            textBox7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            textBox7.Location = new Point(483, 492);
            textBox7.Margin = new Padding(4, 5, 4, 5);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(365, 31);
            textBox7.TabIndex = 16;
            textBox7.TextChanged += textBox7_TextChanged;
            // 
            // maleText
            // 
            maleText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            maleText.AutoSize = true;
            maleText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            maleText.Location = new Point(484, 247);
            maleText.Margin = new Padding(4, 5, 4, 5);
            maleText.Name = "maleText";
            maleText.Size = new Size(92, 36);
            maleText.TabIndex = 17;
            maleText.TabStop = true;
            maleText.Text = "Male";
            maleText.UseVisualStyleBackColor = true;
            maleText.CheckedChanged += maleText_CheckedChanged;
            // 
            // femaleText
            // 
            femaleText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            femaleText.AutoSize = true;
            femaleText.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            femaleText.Location = new Point(649, 247);
            femaleText.Margin = new Padding(4, 5, 4, 5);
            femaleText.Name = "femaleText";
            femaleText.Size = new Size(116, 36);
            femaleText.TabIndex = 18;
            femaleText.TabStop = true;
            femaleText.Text = "Female";
            femaleText.UseVisualStyleBackColor = true;
            femaleText.CheckedChanged += femaleText_CheckedChanged;
            // 
            // txtAge1
            // 
            txtAge1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtAge1.Location = new Point(483, 305);
            txtAge1.Margin = new Padding(4, 5, 4, 5);
            txtAge1.Name = "txtAge1";
            txtAge1.Size = new Size(365, 31);
            txtAge1.TabIndex = 19;
            txtAge1.TextChanged += textBox3_TextChanged_1;
            // 
            // TechnicianRegisterForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1143, 750);
            Controls.Add(txtAge1);
            Controls.Add(femaleText);
            Controls.Add(maleText);
            Controls.Add(textBox7);
            Controls.Add(passText);
            Controls.Add(cnlbtn);
            Controls.Add(btnSave);
            Controls.Add(txtPhnNmbr);
            Controls.Add(textBox5);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(txtPhoneNumber1);
            Controls.Add(txtEmail);
            Controls.Add(txtAge);
            Controls.Add(txtGender);
            Controls.Add(txtTechnicianID);
            Controls.Add(txtName);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "TechnicianRegisterForm";
            Text = "TechnicianRegisterForm";
            Load += TechnicianRegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label txtName;
        private Label txtTechnicianID;
        private Label txtGender;
        private Label txtAge;
        private Label txtEmail;
        private Label txtPhoneNumber1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox5;
        private TextBox txtPhnNmbr;
        private Button btnSave;
        private Button cnlbtn;
        private Label passText;
        private TextBox textBox7;
        private RadioButton maleText;
        private RadioButton femaleText;
        private TextBox txtAge1;
    }
}