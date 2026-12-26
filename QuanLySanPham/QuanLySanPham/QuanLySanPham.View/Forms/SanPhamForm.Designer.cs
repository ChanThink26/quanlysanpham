namespace QuanLySanPham.View.Forms
{
    partial class SanPhamForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTieuDe = new Label();
            lblLocLoai = new Label();
            cboLocLoai = new ComboBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            dgvSanPham = new DataGridView();
            grpThongTin = new GroupBox();
            lblMaSP = new Label();
            txtMaSP = new TextBox();
            lblTenSP = new Label();
            txtTenSP = new TextBox();
            lblLoaiHang = new Label();
            cboLoaiHang = new ComboBox();
            lblDonGia = new Label();
            nudDonGia = new NumericUpDown();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            lblDonVi = new Label();
            cboDonVi = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            errorProvider1 = new ErrorProvider(components);
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Text = "QUẢN LÝ SẢN PHẨM THEO LOẠI HÀNG";
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.SteelBlue;
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 0;
            // 
            // lblLocLoai
            // 
            lblLocLoai.Text = "Loại hàng:";
            lblLocLoai.Location = new Point(20, 68);
            lblLocLoai.AutoSize = true;
            lblLocLoai.Name = "lblLocLoai";
            lblLocLoai.TabIndex = 1;
            // 
            // cboLocLoai
            // 
            cboLocLoai.Location = new Point(110, 65);
            cboLocLoai.Size = new Size(220, 28);
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.SelectionChangeCommitted += cboLocLoai_SelectionChangeCommitted;
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.TabIndex = 2;
            // 
            // lblTimKiem
            // 
            lblTimKiem.Text = "Tìm (mã/tên):";
            lblTimKiem.Location = new Point(360, 68);
            lblTimKiem.AutoSize = true;
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.TabIndex = 3;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(470, 65);
            txtTimKiem.Size = new Size(250, 27);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 4;
            // 
            // btnTim
            // 
            btnTim.Text = "Tìm";
            btnTim.Location = new Point(730, 60);
            btnTim.Size = new Size(90, 36);
            btnTim.Click += btnTim_Click;
            btnTim.Name = "btnTim";
            btnTim.TabIndex = 5;
            // 
            // dgvSanPham
            // 
            dgvSanPham.Location = new Point(20, 105);
            dgvSanPham.Size = new Size(680, 495);
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AllowUserToDeleteRows = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.MultiSelect = false;
            dgvSanPham.RowHeadersWidth = 30;
            dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanPham.BackgroundColor = SystemColors.Window;
            dgvSanPham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
            dgvSanPham.Name = "dgvSanPham";
            dgvSanPham.TabIndex = 6;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaSP);
            grpThongTin.Controls.Add(txtMaSP);
            grpThongTin.Controls.Add(lblTenSP);
            grpThongTin.Controls.Add(txtTenSP);
            grpThongTin.Controls.Add(lblLoaiHang);
            grpThongTin.Controls.Add(cboLoaiHang);
            grpThongTin.Controls.Add(lblDonGia);
            grpThongTin.Controls.Add(nudDonGia);
            grpThongTin.Controls.Add(lblSoLuong);
            grpThongTin.Controls.Add(nudSoLuong);
            grpThongTin.Controls.Add(lblDonVi);
            grpThongTin.Controls.Add(cboDonVi);
            grpThongTin.Text = "Thông tin sản phẩm";
            grpThongTin.Location = new Point(715, 100);
            grpThongTin.Size = new Size(365, 290);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpThongTin.Name = "grpThongTin";
            grpThongTin.TabIndex = 7;
            // 
            // lblMaSP
            // 
            lblMaSP.Text = "Mã SP:";
            lblMaSP.Location = new Point(15, 35);
            lblMaSP.AutoSize = true;
            lblMaSP.Name = "lblMaSP";
            lblMaSP.TabIndex = 8;
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(120, 32);
            txtMaSP.Size = new Size(225, 27);
            txtMaSP.MaxLength = 10;
            txtMaSP.CharacterCasing = CharacterCasing.Upper;
            txtMaSP.Name = "txtMaSP";
            txtMaSP.TabIndex = 9;
            // 
            // lblTenSP
            // 
            lblTenSP.Text = "Tên SP:";
            lblTenSP.Location = new Point(15, 75);
            lblTenSP.AutoSize = true;
            lblTenSP.Name = "lblTenSP";
            lblTenSP.TabIndex = 10;
            // 
            // txtTenSP
            // 
            txtTenSP.Location = new Point(120, 72);
            txtTenSP.Size = new Size(225, 27);
            txtTenSP.MaxLength = 150;
            txtTenSP.Name = "txtTenSP";
            txtTenSP.TabIndex = 11;
            // 
            // lblLoaiHang
            // 
            lblLoaiHang.Text = "Loại hàng:";
            lblLoaiHang.Location = new Point(15, 115);
            lblLoaiHang.AutoSize = true;
            lblLoaiHang.Name = "lblLoaiHang";
            lblLoaiHang.TabIndex = 12;
            // 
            // cboLoaiHang
            // 
            cboLoaiHang.Location = new Point(120, 112);
            cboLoaiHang.Size = new Size(225, 28);
            cboLoaiHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiHang.Name = "cboLoaiHang";
            cboLoaiHang.TabIndex = 13;
            // 
            // lblDonGia
            // 
            lblDonGia.Text = "Đơn giá:";
            lblDonGia.Location = new Point(15, 155);
            lblDonGia.AutoSize = true;
            lblDonGia.Name = "lblDonGia";
            lblDonGia.TabIndex = 14;
            // 
            // nudDonGia
            // 
            nudDonGia.Location = new Point(120, 152);
            nudDonGia.Size = new Size(225, 27);
            nudDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudDonGia.ThousandsSeparator = true;
            nudDonGia.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudDonGia.Name = "nudDonGia";
            nudDonGia.TabIndex = 15;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Text = "Số lượng:";
            lblSoLuong.Location = new Point(15, 195);
            lblSoLuong.AutoSize = true;
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.TabIndex = 16;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(120, 192);
            nudSoLuong.Size = new Size(225, 27);
            nudSoLuong.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.TabIndex = 17;
            // 
            // lblDonVi
            // 
            lblDonVi.Text = "Đơn vị:";
            lblDonVi.Location = new Point(15, 235);
            lblDonVi.AutoSize = true;
            lblDonVi.Name = "lblDonVi";
            lblDonVi.TabIndex = 18;
            // 
            // cboDonVi
            // 
            cboDonVi.Location = new Point(120, 232);
            cboDonVi.Size = new Size(225, 28);
            cboDonVi.MaxLength = 20;
            cboDonVi.Items.AddRange(new object[] { "Cái", "Hộp", "Chai", "Gói", "Kg", "Thùng" });
            cboDonVi.Name = "cboDonVi";
            cboDonVi.TabIndex = 19;
            // 
            // btnThem
            // 
            btnThem.Text = "Thêm";
            btnThem.Location = new Point(730, 405);
            btnThem.Size = new Size(105, 36);
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.Click += btnThem_Click;
            btnThem.Name = "btnThem";
            btnThem.TabIndex = 20;
            // 
            // btnSua
            // 
            btnSua.Text = "Sửa";
            btnSua.Location = new Point(845, 405);
            btnSua.Size = new Size(105, 36);
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.Click += btnSua_Click;
            btnSua.Name = "btnSua";
            btnSua.TabIndex = 21;
            // 
            // btnXoa
            // 
            btnXoa.Text = "Xóa";
            btnXoa.Location = new Point(960, 405);
            btnXoa.Size = new Size(105, 36);
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.Click += btnXoa_Click;
            btnXoa.Name = "btnXoa";
            btnXoa.TabIndex = 22;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(730, 450);
            btnLamMoi.Size = new Size(105, 36);
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Click += btnLamMoi_Click;
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.TabIndex = 23;
            // 
            // btnDong
            // 
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(960, 564);
            btnDong.Size = new Size(105, 36);
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.Click += btnDong_Click;
            btnDong.Name = "btnDong";
            btnDong.TabIndex = 24;
            // 
            // errorProvider1
            // 
            // 
            // SanPhamForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 620);
            Controls.Add(lblTieuDe);
            Controls.Add(lblLocLoai);
            Controls.Add(cboLocLoai);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(dgvSanPham);
            Controls.Add(grpThongTin);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            AcceptButton = btnTim;
            Load += SanPhamForm_Load;
            Name = "SanPhamForm";
            Text = "Quản lý sản phẩm";
            ((System.ComponentModel.ISupportInitialize)dgvSanPham).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblLocLoai;
        private ComboBox cboLocLoai;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView dgvSanPham;
        private GroupBox grpThongTin;
        private Label lblMaSP;
        private TextBox txtMaSP;
        private Label lblTenSP;
        private TextBox txtTenSP;
        private Label lblLoaiHang;
        private ComboBox cboLoaiHang;
        private Label lblDonGia;
        private NumericUpDown nudDonGia;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Label lblDonVi;
        private ComboBox cboDonVi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnDong;
        private ErrorProvider errorProvider1;
    }
}
