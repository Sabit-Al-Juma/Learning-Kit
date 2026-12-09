namespace Final_Lab_1
{
    partial class welcome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(welcome));
            label1 = new Label();
            firstName = new TextBox();
            label2 = new Label();
            lastName = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            button1 = new Button();
            can = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            label1.Click += label1_Click;
            // 
            // firstName
            // 
            firstName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            firstName.Location = new Point(12, 27);
            firstName.Name = "firstName";
            firstName.Size = new Size(458, 23);
            firstName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 64);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "Last Name";
            // 
            // lastName
            // 
            lastName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lastName.Location = new Point(12, 82);
            lastName.Name = "lastName";
            lastName.Size = new Size(457, 23);
            lastName.TabIndex = 3;
            lastName.Text = "Last Name";
            lastName.TextChanged += textBox2_TextChanged;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(button1, 0, 0);
            tableLayoutPanel1.Controls.Add(can, 1, 0);
            tableLayoutPanel1.Location = new Point(12, 339);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(457, 47);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(222, 41);
            button1.TabIndex = 0;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // can
            // 
            can.Location = new Point(231, 3);
            can.Name = "can";
            can.Size = new Size(223, 41);
            can.TabIndex = 1;
            can.Text = "Cancel";
            can.UseVisualStyleBackColor = true;
            can.Click += lastName1_Click;
            // 
            // welcome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(485, 410);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lastName);
            Controls.Add(label2);
            Controls.Add(firstName);
            Controls.Add(label1);
            ForeColor = SystemColors.ActiveCaptionText;
            MinimumSize = new Size(501, 449);
            Name = "welcome";
            Text = "WELCOME";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox firstName;
        private Label label2;
        private TextBox lastName;
        private TableLayoutPanel tableLayoutPanel1;
        private Button button1;
        private Button can;
    }
}
