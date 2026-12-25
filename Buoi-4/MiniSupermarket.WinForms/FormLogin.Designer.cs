namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubTitle;
        private Label lblUser;
        private Label lblPass;
        private Label lblHint;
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
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblHint = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            panelHeader.SuspendLayout();
            SuspendLayout();

            // panelHeader
            panelHeader.BackColor = Color.FromArgb(24, 30, 48);
            panelHeader.Controls.Add(lblSubTitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 82;
            panelHeader.Name = "panelHeader";

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(48, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "🌿 MỘC GARDEN - HỆ THỐNG BÁN LẺ";

            // lblSubTitle
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblSubTitle.ForeColor = Color.FromArgb(180, 215, 195);
            lblSubTitle.Location = new Point(92, 48);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Text = "Quản lý Kho hàng & Quầy POS Rau củ quả sạch";

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F);
            lblUser.Location = new Point(45, 112);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(140, 108);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(255, 25);
            txtUser.TabIndex = 0;
            txtUser.Text = "admin";

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F);
            lblPass.Location = new Point(45, 154);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(140, 150);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(255, 25);
            txtPass.TabIndex = 1;
            txtPass.Text = "123456";
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(34, 139, 87);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(140, 195);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(255, 40);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // lblHint
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(35, 252);
            lblHint.Name = "lblHint";
            lblHint.Text = "Tài khoản mẫu: admin | cashier01 | warehouse01 (Mật khẩu: 123456)";

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(445, 288);
            Controls.Add(lblHint);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Tiệm Rau củ quả sạch Mộc Garden";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
