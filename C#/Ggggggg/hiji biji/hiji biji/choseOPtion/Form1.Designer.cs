namespace choseOPtion
{
    partial class choseOp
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
            label1 = new Label();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            AdminLogin = new Button();
            technicianText = new Button();
            clientText = new Button();
            btnexit = new Button();
            button1 = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 54);
            label1.Name = "label1";
            label1.Size = new Size(474, 30);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Technician Coordination Platform!\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(314, 112);
            label2.Name = "label2";
            label2.Size = new Size(149, 21);
            label2.TabIndex = 1;
            label2.Text = "Chose your option:";
            label2.Click += label2_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(AdminLogin, 0, 0);
            tableLayoutPanel1.Controls.Add(technicianText, 0, 1);
            tableLayoutPanel1.Controls.Add(clientText, 0, 2);
            tableLayoutPanel1.Controls.Add(button1, 0, 3);
            tableLayoutPanel1.Location = new Point(297, 158);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tableLayoutPanel1.Size = new Size(178, 125);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // AdminLogin
            // 
            AdminLogin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            AdminLogin.BackColor = SystemColors.GradientInactiveCaption;
            AdminLogin.Location = new Point(3, 3);
            AdminLogin.Name = "AdminLogin";
            AdminLogin.Size = new Size(172, 25);
            AdminLogin.TabIndex = 0;
            AdminLogin.Text = "Admin";
            AdminLogin.UseVisualStyleBackColor = false;
            AdminLogin.Click += adminText_Click;
            // 
            // technicianText
            // 
            technicianText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            technicianText.BackColor = SystemColors.GradientInactiveCaption;
            technicianText.Location = new Point(3, 34);
            technicianText.Name = "technicianText";
            technicianText.Size = new Size(172, 25);
            technicianText.TabIndex = 1;
            technicianText.Text = "Technician";
            technicianText.UseVisualStyleBackColor = false;
            technicianText.Click += technicianText_Click;
            // 
            // clientText
            // 
            clientText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            clientText.BackColor = SystemColors.GradientInactiveCaption;
            clientText.Location = new Point(3, 65);
            clientText.Name = "clientText";
            clientText.Size = new Size(172, 24);
            clientText.TabIndex = 2;
            clientText.Text = "Client";
            clientText.UseVisualStyleBackColor = false;
            clientText.Click += clientText_Click;
            // 
            // btnexit
            // 
            btnexit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnexit.BackColor = SystemColors.GradientInactiveCaption;
            btnexit.Location = new Point(343, 325);
            btnexit.MaximumSize = new Size(75, 23);
            btnexit.MinimumSize = new Size(75, 23);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(75, 23);
            btnexit.TabIndex = 3;
            btnexit.Text = "Exit";
            btnexit.UseVisualStyleBackColor = false;
            btnexit.Click += btnexit_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.GradientInactiveCaption;
            button1.Location = new Point(3, 95);
            button1.Name = "button1";
            button1.Size = new Size(172, 27);
            button1.TabIndex = 3;
            button1.Text = "Support";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // choseOp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 449);
            Controls.Add(btnexit);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "choseOp";
            Text = "Chose";
            Load += choseOp_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel1;
        private Button AdminLogin;
        private Button technicianText;
        private Button clientText;
        private Button btnexit;
        private Button button1;
    }
}
