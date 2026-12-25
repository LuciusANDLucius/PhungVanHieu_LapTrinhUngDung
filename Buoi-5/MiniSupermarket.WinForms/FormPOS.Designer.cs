namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelLeft;
        private Panel panelRight;
        private Panel panelScanBar;
        private Panel panelCartActions;
        private Label lblScanBarcode;
        private TextBox txtBarcode;
        private ComboBox cboQuickProduct;
        private Button btnScanBarcode;
        private DataGridView dgvCart;
        private Button btnIncreaseQty;
        private Button btnDecreaseQty;
        private Button btnRemoveItem;
        private Button btnCancelOrder;
        private Label lblCacheStatus;

        private Label lblPaymentHeader;
        private Label lblCustomerPhoneTitle;
        private TextBox txtCustomerPhone;
        private Button btnLookupCustomer;
        private Label lblCustomerName;
        private Label lblTotalTitle;
        private Label lblTotalAmount;
        private Label lblCashTitle;
        private TextBox txtCashReceived;
        private Label lblChangeTitle;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;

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
            panelLeft = new Panel();
            panelRight = new Panel();
            panelScanBar = new Panel();
            panelCartActions = new Panel();
            lblScanBarcode = new Label();
            txtBarcode = new TextBox();
            cboQuickProduct = new ComboBox();
            btnScanBarcode = new Button();
            dgvCart = new DataGridView();
            btnIncreaseQty = new Button();
            btnDecreaseQty = new Button();
            btnRemoveItem = new Button();
            btnCancelOrder = new Button();
            lblCacheStatus = new Label();

            lblPaymentHeader = new Label();
            lblCustomerPhoneTitle = new Label();
            txtCustomerPhone = new TextBox();
            btnLookupCustomer = new Button();
            lblCustomerName = new Label();
            lblTotalTitle = new Label();
            lblTotalAmount = new Label();
            lblCashTitle = new Label();
            txtCashReceived = new TextBox();
            lblChangeTitle = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            panelScanBar.SuspendLayout();
            panelCartActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // panelScanBar
            panelScanBar.BackColor = Color.White;
            panelScanBar.Dock = DockStyle.Top;
            panelScanBar.Height = 58;
            panelScanBar.Padding = new Padding(10);

            lblScanBarcode.AutoSize = true;
            lblScanBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblScanBarcode.Location = new Point(10, 19);
            lblScanBarcode.Text = "Quét mã vạch:";

            txtBarcode.Font = new Font("Segoe UI", 10.5F);
            txtBarcode.Location = new Point(112, 15);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "Nhập/quét Barcode + Enter (VD: 8936001000011)";
            txtBarcode.Size = new Size(235, 26);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            cboQuickProduct.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboQuickProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuickProduct.Font = new Font("Segoe UI", 9.5F);
            cboQuickProduct.Location = new Point(355, 16);
            cboQuickProduct.Name = "cboQuickProduct";
            cboQuickProduct.Size = new Size(195, 25);

            btnScanBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnScanBarcode.BackColor = Color.FromArgb(41, 100, 180);
            btnScanBarcode.FlatAppearance.BorderSize = 0;
            btnScanBarcode.FlatStyle = FlatStyle.Flat;
            btnScanBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnScanBarcode.ForeColor = Color.White;
            btnScanBarcode.Location = new Point(558, 14);
            btnScanBarcode.Name = "btnScanBarcode";
            btnScanBarcode.Size = new Size(95, 29);
            btnScanBarcode.Text = "+ Thêm món";
            btnScanBarcode.UseVisualStyleBackColor = false;
            btnScanBarcode.Click += btnScanBarcode_Click;

            panelScanBar.Controls.Add(btnScanBarcode);
            panelScanBar.Controls.Add(cboQuickProduct);
            panelScanBar.Controls.Add(txtBarcode);
            panelScanBar.Controls.Add(lblScanBarcode);

            // panelCartActions
            panelCartActions.BackColor = Color.White;
            panelCartActions.Dock = DockStyle.Bottom;
            panelCartActions.Height = 46;

            btnIncreaseQty.Location = new Point(10, 8);
            btnIncreaseQty.Size = new Size(100, 30);
            btnIncreaseQty.Text = "+ Tăng SL";
            btnIncreaseQty.Click += btnIncreaseQty_Click;

            btnDecreaseQty.Location = new Point(118, 8);
            btnDecreaseQty.Size = new Size(100, 30);
            btnDecreaseQty.Text = "- Giảm SL";
            btnDecreaseQty.Click += btnDecreaseQty_Click;

            btnRemoveItem.Location = new Point(226, 8);
            btnRemoveItem.Size = new Size(115, 30);
            btnRemoveItem.Text = "Xóa dòng chọn";
            btnRemoveItem.Click += btnRemoveItem_Click;

            btnCancelOrder.BackColor = Color.FromArgb(211, 84, 0);
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(349, 8);
            btnCancelOrder.Size = new Size(155, 30);
            btnCancelOrder.Text = "Hủy đơn & Hoàn kho";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;

            lblCacheStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCacheStatus.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblCacheStatus.ForeColor = Color.DimGray;
            lblCacheStatus.Location = new Point(510, 15);
            lblCacheStatus.Size = new Size(150, 18);
            lblCacheStatus.Text = "DataTable Cache...";
            lblCacheStatus.TextAlign = ContentAlignment.MiddleRight;

            panelCartActions.Controls.Add(lblCacheStatus);
            panelCartActions.Controls.Add(btnCancelOrder);
            panelCartActions.Controls.Add(btnRemoveItem);
            panelCartActions.Controls.Add(btnDecreaseQty);
            panelCartActions.Controls.Add(btnIncreaseQty);

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowTemplate.Height = 30;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // panelLeft (65% chiều ngang - Giỏ hàng thanh toán)
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelCartActions);
            panelLeft.Controls.Add(panelScanBar);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Padding = new Padding(4, 4, 8, 4);

            // Khu vực Phải (35% chiều ngang - Thông tin Khách hàng & Thanh toán)
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(16);
            panelRight.Width = 355;

            lblPaymentHeader.AutoSize = true;
            lblPaymentHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblPaymentHeader.Location = new Point(18, 16);
            lblPaymentHeader.Text = "THÔNG TIN THANH TOÁN POS";

            lblCustomerPhoneTitle.AutoSize = true;
            lblCustomerPhoneTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomerPhoneTitle.Location = new Point(18, 56);
            lblCustomerPhoneTitle.Text = "SĐT Khách hàng thân thiết (Tích điểm):";

            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(18, 80);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            txtCustomerPhone.Size = new Size(220, 26);
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;

            btnLookupCustomer.BackColor = Color.FromArgb(52, 73, 94);
            btnLookupCustomer.FlatAppearance.BorderSize = 0;
            btnLookupCustomer.FlatStyle = FlatStyle.Flat;
            btnLookupCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLookupCustomer.ForeColor = Color.White;
            btnLookupCustomer.Location = new Point(246, 79);
            btnLookupCustomer.Size = new Size(88, 28);
            btnLookupCustomer.Text = "Tra cứu";
            btnLookupCustomer.UseVisualStyleBackColor = false;
            btnLookupCustomer.Click += btnLookupCustomer_Click;

            lblCustomerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.DimGray;
            lblCustomerName.Location = new Point(18, 114);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(318, 38);
            lblCustomerName.Text = "Khách vãng lai (Mặc định ID #15)";

            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalTitle.Location = new Point(18, 168);
            lblTotalTitle.Text = "TỔNG TIỀN CẦN THANH TOÁN:";

            lblTotalAmount.BackColor = Color.FromArgb(236, 250, 242);
            lblTotalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(22, 128, 72);
            lblTotalAmount.Location = new Point(18, 194);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(316, 54);
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            lblCashTitle.AutoSize = true;
            lblCashTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashTitle.Location = new Point(18, 266);
            lblCashTitle.Text = "Tiền khách đưa (VNĐ):";

            txtCashReceived.Font = new Font("Segoe UI", 12F);
            txtCashReceived.Location = new Point(18, 290);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Size = new Size(316, 29);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeTitle.Location = new Point(18, 336);
            lblChangeTitle.Text = "Tiền thừa trả lại khách:";

            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblChange.Location = new Point(18, 360);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(316, 32);
            lblChange.Text = "0 đ";

            btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.BackColor = Color.FromArgb(22, 138, 76);
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(18, 515);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(316, 52);
            btnCheckout.Text = "THANH TOÁN & IN ĐƠN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnClearCart.BackColor = Color.FromArgb(192, 57, 43);
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(18, 576);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(316, 38);
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            panelRight.Controls.Add(btnClearCart);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(lblChangeTitle);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblCashTitle);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblTotalTitle);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(btnLookupCustomer);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(lblCustomerPhoneTitle);
            panelRight.Controls.Add(lblPaymentHeader);

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1030, 635);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Màn hình Bán hàng Quầy POS - Mộc Garden";
            Load += FormPOS_Load;
            KeyDown += FormPOS_KeyDown;

            panelLeft.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            panelScanBar.ResumeLayout(false);
            panelScanBar.PerformLayout();
            panelCartActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
        }
    }
}
