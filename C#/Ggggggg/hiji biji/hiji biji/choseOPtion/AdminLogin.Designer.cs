namespace choseOPtion
{
    partial class AdminLogin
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
            NameText = new Label();
            loginInfo = new Label();
            txtName = new TextBox();
            PassText = new Label();
            txtPassword = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // NameText
            // 
            NameText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            NameText.AutoSize = true;
            NameText.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            NameText.Location = new Point(290, 203);
            NameText.Margin = new Padding(4, 0, 4, 0);
            NameText.MinimumSize = new Size(134, 35);
            NameText.Name = "NameText";
            NameText.Size = new Size(134, 35);
            NameText.TabIndex = 0;
            NameText.Text = "Username:";
            NameText.Click += NameText_Click;
            // 
            // loginInfo
            // 
            loginInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            loginInfo.AutoSize = true;
            loginInfo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginInfo.Location = new Point(290, 102);
            loginInfo.Margin = new Padding(4, 0, 4, 0);
            loginInfo.MinimumSize = new Size(461, 50);
            loginInfo.Name = "loginInfo";
            loginInfo.Size = new Size(489, 50);
            loginInfo.TabIndex = 1;
            loginInfo.Text = "Enter Admin Login Information";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtName.Location = new Point(290, 243);
            txtName.Margin = new Padding(4, 5, 4, 5);
            txtName.MinimumSize = new Size(367, 23);
            txtName.Name = "txtName";
            txtName.Size = new Size(367, 31);
            txtName.TabIndex = 2;
            // 
            // PassText
            // 
            PassText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            PassText.AutoSize = true;
            PassText.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PassText.Location = new Point(290, 303);
            PassText.Margin = new Padding(4, 0, 4, 0);
            PassText.MinimumSize = new Size(134, 35);
            PassText.Name = "PassText";
            PassText.Size = new Size(134, 35);
            PassText.TabIndex = 3;
            PassText.Text = "Password:";
            PassText.Click += PassText_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(290, 343);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.MaximumSize = new Size(361, 31);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(361, 31);
            txtPassword.TabIndex = 4;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // btnOk
            // 
            btnOk.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnOk.Location = new Point(551, 443);
            btnOk.Margin = new Padding(4, 5, 4, 5);
            btnOk.MaximumSize = new Size(114, 43);
            btnOk.MinimumSize = new Size(114, 43);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(114, 43);
            btnOk.TabIndex = 5;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCancel.Location = new Point(290, 443);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.MaximumSize = new Size(114, 43);
            btnCancel.MinimumSize = new Size(114, 43);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(114, 43);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // AdminLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1117, 638);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(txtPassword);
            Controls.Add(PassText);
            Controls.Add(txtName);
            Controls.Add(loginInfo);
            Controls.Add(NameText);
            Margin = new Padding(4, 5, 4, 5);
            Name = "AdminLogin";
            Text = "AdminLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label NameText;
        private Label loginInfo;
        private TextBox txtName;
        private Label PassText;
        private TextBox txtPassword;
        private Button btnOk;
        private Button btnCancel;
    }
}