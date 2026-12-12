namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(75, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(270, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MỘC GARDEN - ĐĂNG NHẬP";

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(40, 80);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(80, 15);
            lblUser.TabIndex = 1;
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Location = new Point(135, 77);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(210, 23);
            txtUser.TabIndex = 2;

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(40, 120);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(80, 15);
            lblPass.TabIndex = 3;
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Location = new Point(135, 117);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(210, 23);
            txtPass.TabIndex = 4;
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.Location = new Point(135, 165);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(210, 35);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 231);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Tiệm Rau củ quả sạch Mộc Garden";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}


