namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblName;
        private Label lblPhone;
        private Label lblAddress;
        private Label lblPoints;
        private Label lblSearch;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnRefresh;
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
            lblName = new Label();
            lblPhone = new Label();
            lblAddress = new Label();
            lblPoints = new Label();
            lblSearch = new Label();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnRefresh = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // lblName
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 15);
            lblName.Text = "Tên khách hàng:";

            // txtCustomerName
            txtCustomerName.Location = new Point(130, 17);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(230, 23);

            // lblPhone
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 52);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(85, 15);
            lblPhone.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Location = new Point(130, 49);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(230, 23);

            // lblAddress
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 84);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(50, 15);
            lblAddress.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Location = new Point(130, 81);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(230, 23);

            // lblPoints
            lblPoints.AutoSize = true;
            lblPoints.Location = new Point(20, 116);
            lblPoints.Name = "lblPoints";
            lblPoints.Size = new Size(85, 15);
            lblPoints.Text = "Điểm tích lũy:";

            // txtRewardPoints
            txtRewardPoints.Location = new Point(130, 113);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(230, 23);
            txtRewardPoints.Text = "0";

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

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(390, 84);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(60, 15);
            lblSearch.Text = "Tìm kiếm:";

            // txtSearch
            txtSearch.Location = new Point(460, 81);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(160, 23);

            // btnSearch
            btnSearch.Location = new Point(630, 79);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;

            // btnRefresh
            btnRefresh.Location = new Point(630, 112);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 28);
            btnRefresh.Text = "Tải lại";
            btnRefresh.Click += btnRefresh_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(20, 155);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(705, 280);
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 455);
            Controls.Add(dgvCustomers);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblPoints);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPhone);
            Controls.Add(txtCustomerName);
            Controls.Add(lblName);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng - MiniSupermarket";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
