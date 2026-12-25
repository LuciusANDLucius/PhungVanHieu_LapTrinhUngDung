namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelTopForm;
        private DataGridView dgvUsers;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cboRole;
        private Label lblSelectedStatus;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;
        private Button btnLoad;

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
            panelTopForm = new Panel();
            dgvUsers = new DataGridView();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblSelectedStatus = new Label();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            btnLoad = new Button();

            panelTopForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            panelTopForm.BackColor = Color.White;
            panelTopForm.Dock = DockStyle.Top;
            panelTopForm.Height = 148;

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(20, 18);
            lblUsername.Text = "Tên đăng nhập:";
            txtUsername.Location = new Point(125, 15);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(200, 23);

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(350, 18);
            lblFullName.Text = "Họ và tên:";
            txtFullName.Location = new Point(430, 15);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(240, 23);

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 56);
            lblPassword.Text = "Mật khẩu:";
            txtPassword.Location = new Point(125, 53);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Để trống = 123456 khi Reset";
            txtPassword.Size = new Size(200, 23);
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.Location = new Point(350, 56);
            lblRole.Text = "Vai trò:";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(430, 53);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(240, 23);

            btnAddUser.BackColor = Color.FromArgb(22, 138, 76);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(125, 96);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(155, 34);
            btnAddUser.Text = "+ Tạo tài khoản";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = Color.FromArgb(41, 100, 180);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(292, 96);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(165, 34);
            btnResetPassword.Text = "Đặt lại mật khẩu";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = Color.FromArgb(211, 84, 0);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(469, 96);
            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Size = new Size(175, 34);
            btnToggleLock.Text = "Khóa / Mở khóa TK";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;

            btnLoad.BackColor = Color.FromArgb(108, 117, 125);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(656, 96);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(115, 34);
            btnLoad.Text = "Làm mới";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            lblSelectedStatus.AutoSize = true;
            lblSelectedStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSelectedStatus.ForeColor = Color.DimGray;
            lblSelectedStatus.Location = new Point(690, 20);
            lblSelectedStatus.Text = "Chưa chọn tài khoản";

            panelTopForm.Controls.Add(lblSelectedStatus);
            panelTopForm.Controls.Add(btnLoad);
            panelTopForm.Controls.Add(btnToggleLock);
            panelTopForm.Controls.Add(btnResetPassword);
            panelTopForm.Controls.Add(btnAddUser);
            panelTopForm.Controls.Add(cboRole);
            panelTopForm.Controls.Add(lblRole);
            panelTopForm.Controls.Add(txtPassword);
            panelTopForm.Controls.Add(lblPassword);
            panelTopForm.Controls.Add(txtFullName);
            panelTopForm.Controls.Add(lblFullName);
            panelTopForm.Controls.Add(txtUsername);
            panelTopForm.Controls.Add(lblUsername);

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeight = 35;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowTemplate.Height = 29;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.CellClick += dgvUsers_CellClick;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1030, 635);
            Controls.Add(dgvUsers);
            Controls.Add(panelTopForm);
            Name = "FormUserManagement";
            Padding = new Padding(4);
            Text = "Quản trị Tài khoản & Phân quyền - Mộc Garden";
            Load += FormUserManagement_Load;

            panelTopForm.ResumeLayout(false);
            panelTopForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }
    }
}
