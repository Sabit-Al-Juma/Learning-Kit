namespace practicing_project
{
    partial class login1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            firstName1 = new Label();
            label1 = new Label();
            firstNameText = new TextBox();
            label2 = new Label();
            lastNameText = new TextBox();
            phoneNumberText = new Label();
            phnNumbrText = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            OkBtn = new Button();
            CancleBtn = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // firstName1
            // 
            firstName1.AutoSize = true;
            firstName1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstName1.Location = new Point(70, 82);
            firstName1.Name = "firstName1";
            firstName1.Size = new Size(74, 17);
            firstName1.TabIndex = 0;
            firstName1.Text = "First Name";
            firstName1.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(270, 23);
            label1.Name = "label1";
            label1.Size = new Size(136, 37);
            label1.TabIndex = 1;
            label1.Text = "Welcome";
            label1.Click += label1_Click_1;
            // 
            // firstNameText
            // 
            firstNameText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            firstNameText.Location = new Point(70, 102);
            firstNameText.Name = "firstNameText";
            firstNameText.Size = new Size(237, 23);
            firstNameText.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(70, 144);
            label2.Name = "label2";
            label2.Size = new Size(72, 17);
            label2.TabIndex = 3;
            label2.Text = "Last Name";
            label2.Click += label2_Click;
            // 
            // lastNameText
            // 
            lastNameText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lastNameText.Location = new Point(70, 164);
            lastNameText.Name = "lastNameText";
            lastNameText.Size = new Size(237, 23);
            lastNameText.TabIndex = 4;
            // 
            // phoneNumberText
            // 
            phoneNumberText.AutoSize = true;
            phoneNumberText.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            phoneNumberText.Location = new Point(70, 204);
            phoneNumberText.Name = "phoneNumberText";
            phoneNumberText.Size = new Size(101, 17);
            phoneNumberText.TabIndex = 5;
            phoneNumberText.Text = "Phone Number";
            phoneNumberText.Click += phoneNumberText_Click;
            // 
            // phnNumbrText
            // 
            phnNumbrText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            phnNumbrText.Location = new Point(70, 224);
            phnNumbrText.Name = "phnNumbrText";
            phnNumbrText.Size = new Size(232, 23);
            phnNumbrText.TabIndex = 6;
            phnNumbrText.TextChanged += phnNumbrText_TextChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(OkBtn, 0, 0);
            tableLayoutPanel1.Controls.Add(CancleBtn, 1, 0);
            tableLayoutPanel1.Location = new Point(152, 295);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(367, 48);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // OkBtn
            // 
            OkBtn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OkBtn.Location = new Point(3, 3);
            OkBtn.Name = "OkBtn";
            OkBtn.Size = new Size(177, 42);
            OkBtn.TabIndex = 0;
            OkBtn.Text = "Ok";
            OkBtn.UseVisualStyleBackColor = true;
            OkBtn.Click += button1_Click;
            // 
            // CancleBtn
            // 
            CancleBtn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CancleBtn.Location = new Point(186, 3);
            CancleBtn.Name = "CancleBtn";
            CancleBtn.Size = new Size(178, 42);
            CancleBtn.TabIndex = 1;
            CancleBtn.Text = "Cancel";
            CancleBtn.UseVisualStyleBackColor = true;
            CancleBtn.Click += button2_Click;
            // 
            // login1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 450);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(phnNumbrText);
            Controls.Add(phoneNumberText);
            Controls.Add(lastNameText);
            Controls.Add(label2);
            Controls.Add(firstNameText);
            Controls.Add(label1);
            Controls.Add(firstName1);
            Name = "login1";
            Text = "Log In";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label firstName1;
        private Label label1;
        private TextBox firstNameText;
        private Label label2;
        private TextBox lastNameText;
        private Label phoneNumberText;
        private TextBox phnNumbrText;
        private TableLayoutPanel tableLayoutPanel1;
        private Button OkBtn;
        private Button CancleBtn;
    }
}
