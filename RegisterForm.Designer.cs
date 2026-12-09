namespace CinemaBookingSystem
{
    partial class RegisterForm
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
            txtRegUsername = new TextBox();
            txtRegPassword = new TextBox();
            btnRegisterSave = new Button();
            btnRegisterCancel = new Button();
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtRegUsername
            // 
            txtRegUsername.Location = new Point(25, 74);
            txtRegUsername.Name = "txtRegUsername";
            txtRegUsername.Size = new Size(347, 30);
            txtRegUsername.TabIndex = 0;
            // 
            // txtRegPassword
            // 
            txtRegPassword.Location = new Point(25, 154);
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.Size = new Size(347, 30);
            txtRegPassword.TabIndex = 2;
            // 
            // btnRegisterSave
            // 
            btnRegisterSave.BackColor = Color.SeaGreen;
            btnRegisterSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegisterSave.ForeColor = Color.White;
            btnRegisterSave.Location = new Point(25, 218);
            btnRegisterSave.Margin = new Padding(3, 4, 3, 4);
            btnRegisterSave.Name = "btnRegisterSave";
            btnRegisterSave.Size = new Size(166, 48);
            btnRegisterSave.TabIndex = 4;
            btnRegisterSave.Text = "Бүртгүүлэх";
            btnRegisterSave.UseVisualStyleBackColor = false;
            btnRegisterSave.Click += btnRegisterSave_Click;
            // 
            // btnRegisterCancel
            // 
            btnRegisterCancel.BackColor = Color.SeaGreen;
            btnRegisterCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegisterCancel.ForeColor = Color.White;
            btnRegisterCancel.Location = new Point(206, 218);
            btnRegisterCancel.Margin = new Padding(3, 4, 3, 4);
            btnRegisterCancel.Name = "btnRegisterCancel";
            btnRegisterCancel.Size = new Size(166, 48);
            btnRegisterCancel.TabIndex = 5;
            btnRegisterCancel.Text = "Буцах";
            btnRegisterCancel.UseVisualStyleBackColor = false;
            btnRegisterCancel.Click += btnRegisterCancel_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkSlateBlue;
            lblTitle.Location = new Point(22, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(411, 67);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "КИНО ТЕАТРЫН БҮРТГҮҮЛЭХ СИСТЕМ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnRegisterCancel);
            groupBox1.Controls.Add(btnRegisterSave);
            groupBox1.Controls.Add(txtRegPassword);
            groupBox1.Controls.Add(txtRegUsername);
            groupBox1.Font = new Font("Segoe UI", 10F);
            groupBox1.Location = new Point(33, 80);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(400, 291);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Системд бүртгүүлэх";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 128);
            label2.Name = "label2";
            label2.Size = new Size(72, 23);
            label2.TabIndex = 3;
            label2.Text = "Нууц үг:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 48);
            label1.Name = "label1";
            label1.Size = new Size(130, 23);
            label1.TabIndex = 5;
            label1.Text = "Бүртгүүлэх нэр:";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 440);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtRegUsername;
        private TextBox txtRegPassword;
        private Button btnRegisterSave;
        private Button btnRegisterCancel;
        private Label lblTitle;
        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
    }
}