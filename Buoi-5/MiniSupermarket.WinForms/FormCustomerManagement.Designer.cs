namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblId;
        private Label lblName;
        private Label lblPhone;
        private Label lblAddress;
        private Label lblPoints;
        private Label lblRank;
        private Label lblSearch;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private ComboBox cboMembershipRank;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnLoad;
        private DataGridView dgvCustomers;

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
            lblId = new Label();
            lblName = new Label();
            lblPhone = new Label();
            lblAddress = new Label();
            lblPoints = new Label();
            lblRank = new Label();
            lblSearch = new Label();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            cboMembershipRank = new ComboBox();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnLoad = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // lblId / txtCustomerId (chỉ đọc, do SQL Server tự sinh Identity)
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 20);
            lblId.Name = "lblId";
            lblId.Text = "Mã khách hàng:";
            txtCustomerId.Location = new Point(130, 17);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(230, 23);

            // lblName / txtCustomerName
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 52);
            lblName.Name = "lblName";
            lblName.Text = "Tên khách hàng:";
            txtCustomerName.Location = new Point(130, 49);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(230, 23);

            // lblPhone / txtPhoneNumber
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 84);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Số điện thoại:";
            txtPhoneNumber.Location = new Point(130, 81);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(230, 23);

            // lblAddress / txtAddress
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 116);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Địa chỉ:";
            txtAddress.Location = new Point(130, 113);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(230, 23);

            // lblPoints / txtRewardPoints
            lblPoints.AutoSize = true;
            lblPoints.Location = new Point(20, 148);
            lblPoints.Name = "lblPoints";
            lblPoints.Text = "Điểm tích lũy:";
            txtRewardPoints.Location = new Point(130, 145);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(230, 23);
            txtRewardPoints.Text = "0";

            // lblRank / cboMembershipRank
            lblRank.AutoSize = true;
            lblRank.Location = new Point(20, 180);
            lblRank.Name = "lblRank";
            lblRank.Text = "Hạng thẻ:";
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(130, 177);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(230, 23);
            cboMembershipRank.SelectedIndex = 0;

            // btnAdd
            btnAdd.Location = new Point(390, 15);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 28);
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(500, 15);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 28);
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(610, 15);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(115, 28);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            // lblSearch / txtSearch / btnSearch
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(390, 84);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Tìm kiếm:";
            txtSearch.Location = new Point(460, 81);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(160, 23);
            btnSearch.Location = new Point(630, 79);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;

            // btnLoad
            btnLoad.Location = new Point(630, 112);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 28);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(20, 215);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(705, 250);
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 485);
            Controls.Add(dgvCustomers);
            Controls.Add(btnLoad);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(cboMembershipRank);
            Controls.Add(lblRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblPoints);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPhone);
            Controls.Add(txtCustomerName);
            Controls.Add(lblName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblId);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mộc Garden - Quản lý Khách hàng";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

