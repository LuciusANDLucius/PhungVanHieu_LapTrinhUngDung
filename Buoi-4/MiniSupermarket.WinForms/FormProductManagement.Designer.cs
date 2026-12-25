namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelTopFilter;
        private Panel panelDetailRight;
        private Label lblFilterKeyword;
        private TextBox txtSearchBarcode;
        private Label lblFilterCat;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private Button btnLowStock;
        private DataGridView dgvProducts;

        private Label lblDetailHeader;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCat;
        private ComboBox cboCategory;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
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
            panelTopFilter = new Panel();
            panelDetailRight = new Panel();
            lblFilterKeyword = new Label();
            txtSearchBarcode = new TextBox();
            lblFilterCat = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            btnLowStock = new Button();
            dgvProducts = new DataGridView();

            lblDetailHeader = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblName = new Label();
            txtProductName = new TextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblCat = new Label();
            cboCategory = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();

            panelTopFilter.SuspendLayout();
            panelDetailRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();

            // panelTopFilter
            panelTopFilter.BackColor = Color.White;
            panelTopFilter.Dock = DockStyle.Top;
            panelTopFilter.Height = 56;

            lblFilterKeyword.AutoSize = true;
            lblFilterKeyword.Location = new Point(14, 19);
            lblFilterKeyword.Text = "Mã vạch / Tên:";

            txtSearchBarcode.Location = new Point(108, 15);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.PlaceholderText = "Nhập mã vạch hoặc tên sản phẩm...";
            txtSearchBarcode.Size = new Size(215, 23);

            lblFilterCat.AutoSize = true;
            lblFilterCat.Location = new Point(338, 19);
            lblFilterCat.Text = "Nhóm hàng:";

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(416, 15);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(210, 23);

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(638, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.Text = "Tìm & Lọc";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnLowStock.BackColor = Color.FromArgb(211, 84, 0);
            btnLowStock.FlatAppearance.BorderSize = 0;
            btnLowStock.FlatStyle = FlatStyle.Flat;
            btnLowStock.ForeColor = Color.White;
            btnLowStock.Location = new Point(742, 13);
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Size = new Size(165, 28);
            btnLowStock.Text = "Sắp hết hàng (<= 20)";
            btnLowStock.UseVisualStyleBackColor = false;
            btnLowStock.Click += btnLowStock_Click;

            panelTopFilter.Controls.Add(btnLowStock);
            panelTopFilter.Controls.Add(btnSearch);
            panelTopFilter.Controls.Add(cboFilterCategory);
            panelTopFilter.Controls.Add(lblFilterCat);
            panelTopFilter.Controls.Add(txtSearchBarcode);
            panelTopFilter.Controls.Add(lblFilterKeyword);

            // panelDetailRight (32% bên phải)
            panelDetailRight.BackColor = Color.White;
            panelDetailRight.Dock = DockStyle.Right;
            panelDetailRight.Width = 330;

            lblDetailHeader.AutoSize = true;
            lblDetailHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblDetailHeader.Location = new Point(18, 14);
            lblDetailHeader.Text = "THÔNG TIN SẢN PHẨM & KHO";

            lblId.AutoSize = true;
            lblId.Location = new Point(18, 50);
            lblId.Text = "Mã SP (Tự động):";
            txtId.Location = new Point(18, 70);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(292, 23);

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(18, 104);
            lblBarcode.Text = "Mã vạch (Barcode):";
            txtBarcode.Location = new Point(18, 124);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(292, 23);

            lblName.AutoSize = true;
            lblName.Location = new Point(18, 158);
            lblName.Text = "Tên sản phẩm:";
            txtProductName.Location = new Point(18, 178);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(292, 23);

            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(18, 212);
            lblPrice.Text = "Đơn giá bán (VNĐ):";
            nudPrice.Increment = 1000m;
            nudPrice.Location = new Point(18, 232);
            nudPrice.Maximum = 100000000m;
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(292, 23);
            nudPrice.ThousandsSeparator = true;

            lblStock.AutoSize = true;
            lblStock.Location = new Point(18, 266);
            lblStock.Text = "Số lượng tồn kho:";
            nudStock.Location = new Point(18, 286);
            nudStock.Maximum = 100000m;
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(292, 23);

            lblCat.AutoSize = true;
            lblCat.Location = new Point(18, 320);
            lblCat.Text = "Thuộc nhóm hàng:";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(18, 340);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(292, 23);

            btnAdd.BackColor = Color.FromArgb(22, 138, 76);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(18, 386);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 36);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(41, 100, 180);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(170, 386);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 36);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(18, 432);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 36);
            btnDelete.Text = "Xóa SP";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            btnLoad.BackColor = Color.FromArgb(108, 117, 125);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(170, 432);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(140, 36);
            btnLoad.Text = "Tải lại / Làm mới";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            panelDetailRight.Controls.Add(btnLoad);
            panelDetailRight.Controls.Add(btnDelete);
            panelDetailRight.Controls.Add(btnUpdate);
            panelDetailRight.Controls.Add(btnAdd);
            panelDetailRight.Controls.Add(cboCategory);
            panelDetailRight.Controls.Add(lblCat);
            panelDetailRight.Controls.Add(nudStock);
            panelDetailRight.Controls.Add(lblStock);
            panelDetailRight.Controls.Add(nudPrice);
            panelDetailRight.Controls.Add(lblPrice);
            panelDetailRight.Controls.Add(txtProductName);
            panelDetailRight.Controls.Add(lblName);
            panelDetailRight.Controls.Add(txtBarcode);
            panelDetailRight.Controls.Add(lblBarcode);
            panelDetailRight.Controls.Add(txtId);
            panelDetailRight.Controls.Add(lblId);
            panelDetailRight.Controls.Add(lblDetailHeader);

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.ColumnHeadersHeight = 35;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 28;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // FormProductManagement (Thứ tự Dock chuẩn: Fill trước -> Right -> Top)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1030, 635);
            Controls.Add(dgvProducts);
            Controls.Add(panelDetailRight);
            Controls.Add(panelTopFilter);
            Name = "FormProductManagement";
            Padding = new Padding(4);
            Text = "Quản lý Sản phẩm & Kho hàng - Mộc Garden";
            Load += FormProductManagement_Load;

            panelTopFilter.ResumeLayout(false);
            panelTopFilter.PerformLayout();
            panelDetailRight.ResumeLayout(false);
            panelDetailRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
        }
    }
}
