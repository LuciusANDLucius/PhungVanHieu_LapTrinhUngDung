namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblName;
        private Label lblDescription;
        private Label lblSearch;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnCustomers;
        private DataGridView dgvCategories;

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
            lblDescription = new Label();
            lblSearch = new Label();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtSearch = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnRefresh = new Button();
            btnCustomers = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // lblName
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(96, 15);
            lblName.Text = "Tên nhóm hàng:";

            // txtCategoryName
            txtCategoryName.Location = new Point(125, 17);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(250, 23);

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 55);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(42, 15);
            lblDescription.Text = "Mô tả:";

            // txtDescription
            txtDescription.Location = new Point(125, 52);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(250, 23);

            // btnAdd
            btnAdd.Location = new Point(400, 15);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 28);
            btnAdd.Text = "Thêm";
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(500, 15);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(90, 28);
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(600, 15);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 28);
            btnDelete.Text = "Xóa";
            btnDelete.Click += btnDelete_Click;

            // btnCustomers (Ẩn khi đã nhúng vào FormMainShell)
            btnCustomers.Location = new Point(500, 50);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(190, 28);
            btnCustomers.Text = "Quản lý Khách hàng";
            btnCustomers.Visible = false;
            btnCustomers.Click += btnCustomers_Click;

            // lblSearch
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(20, 95);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(60, 15);
            lblSearch.Text = "Tìm kiếm:";

            // txtSearch
            txtSearch.Location = new Point(125, 92);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 23);

            // btnSearch
            btnSearch.Location = new Point(400, 90);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 28);
            btnSearch.Text = "Tìm";
            btnSearch.Click += btnSearch_Click;

            // btnRefresh
            btnRefresh.Location = new Point(500, 90);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 28);
            btnRefresh.Text = "Tải lại";
            btnRefresh.Click += btnRefresh_Click;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(20, 135);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(670, 280);
            dgvCategories.CellClick += dgvCategories_CellClick;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(710, 435);
            Controls.Add(dgvCategories);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnCustomers);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblName);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mộc Garden - Quản lý Nhóm hàng";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

