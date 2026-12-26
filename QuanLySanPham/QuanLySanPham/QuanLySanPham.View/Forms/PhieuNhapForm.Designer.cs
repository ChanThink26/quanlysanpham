namespace QuanLySanPham.View.Forms
{
    partial class PhieuNhapForm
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
            lblNgay = new Label();
            dtpNgay = new DateTimePicker();
            lblDsPhieu = new Label();
            dgvPhieuNhap = new DataGridView();
            lblChiTiet = new Label();
            dgvChiTiet = new DataGridView();
            btnXoaPhieu = new Button();
            grpLapPhieu = new GroupBox();
            lblSanPham = new Label();
            cboSanPham = new ComboBox();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            lblGiaNhap = new Label();
            nudGiaNhap = new NumericUpDown();
            btnThemDong = new Button();
            dgvDongMoi = new DataGridView();
            btnXoaDong = new Button();
            lblTongTien = new Label();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            btnLuuPhieu = new Button();
            btnDong = new Button();
            grpLapPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDongMoi).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Text = "PHIẾU NHẬP HÀNG";
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.SteelBlue;
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 0;
            // 
            // lblNgay
            // 
            lblNgay.Text = "Xem phiếu ngày:";
            lblNgay.Location = new Point(20, 68);
            lblNgay.AutoSize = true;
            lblNgay.Name = "lblNgay";
            lblNgay.TabIndex = 1;
            // 
            // dtpNgay
            // 
            dtpNgay.Location = new Point(150, 65);
            dtpNgay.Size = new Size(150, 27);
            dtpNgay.Format = DateTimePickerFormat.Short;
            dtpNgay.ValueChanged += dtpNgay_ValueChanged;
            dtpNgay.Name = "dtpNgay";
            dtpNgay.TabIndex = 2;
            // 
            // lblDsPhieu
            // 
            lblDsPhieu.Text = "Danh sách phiếu:";
            lblDsPhieu.Location = new Point(20, 105);
            lblDsPhieu.AutoSize = true;
            lblDsPhieu.Name = "lblDsPhieu";
            lblDsPhieu.TabIndex = 3;
            // 
            // dgvPhieuNhap
            // 
            dgvPhieuNhap.Location = new Point(20, 130);
            dgvPhieuNhap.Size = new Size(560, 200);
            dgvPhieuNhap.AllowUserToAddRows = false;
            dgvPhieuNhap.AllowUserToDeleteRows = false;
            dgvPhieuNhap.ReadOnly = true;
            dgvPhieuNhap.MultiSelect = false;
            dgvPhieuNhap.RowHeadersWidth = 30;
            dgvPhieuNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuNhap.BackgroundColor = SystemColors.Window;
            dgvPhieuNhap.SelectionChanged += dgvPhieuNhap_SelectionChanged;
            dgvPhieuNhap.Name = "dgvPhieuNhap";
            dgvPhieuNhap.TabIndex = 4;
            // 
            // lblChiTiet
            // 
            lblChiTiet.Text = "Chi tiết phiếu đang chọn:";
            lblChiTiet.Location = new Point(20, 340);
            lblChiTiet.AutoSize = true;
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.TabIndex = 5;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.Location = new Point(20, 365);
            dgvChiTiet.Size = new Size(560, 210);
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.RowHeadersWidth = 30;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = SystemColors.Window;
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.TabIndex = 6;
            // 
            // btnXoaPhieu
            // 
            btnXoaPhieu.Text = "Xóa phiếu";
            btnXoaPhieu.Location = new Point(20, 588);
            btnXoaPhieu.Size = new Size(120, 36);
            btnXoaPhieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXoaPhieu.Click += btnXoaPhieu_Click;
            btnXoaPhieu.Name = "btnXoaPhieu";
            btnXoaPhieu.TabIndex = 7;
            // 
            // grpLapPhieu
            // 
            grpLapPhieu.Controls.Add(lblSanPham);
            grpLapPhieu.Controls.Add(cboSanPham);
            grpLapPhieu.Controls.Add(lblSoLuong);
            grpLapPhieu.Controls.Add(nudSoLuong);
            grpLapPhieu.Controls.Add(lblGiaNhap);
            grpLapPhieu.Controls.Add(nudGiaNhap);
            grpLapPhieu.Controls.Add(btnThemDong);
            grpLapPhieu.Controls.Add(dgvDongMoi);
            grpLapPhieu.Controls.Add(btnXoaDong);
            grpLapPhieu.Controls.Add(lblTongTien);
            grpLapPhieu.Controls.Add(lblGhiChu);
            grpLapPhieu.Controls.Add(txtGhiChu);
            grpLapPhieu.Controls.Add(btnLuuPhieu);
            grpLapPhieu.Text = "Lập phiếu nhập mới";
            grpLapPhieu.Location = new Point(600, 55);
            grpLapPhieu.Size = new Size(560, 520);
            grpLapPhieu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpLapPhieu.Name = "grpLapPhieu";
            grpLapPhieu.TabIndex = 8;
            // 
            // lblSanPham
            // 
            lblSanPham.Text = "Sản phẩm:";
            lblSanPham.Location = new Point(15, 35);
            lblSanPham.AutoSize = true;
            lblSanPham.Name = "lblSanPham";
            lblSanPham.TabIndex = 9;
            // 
            // cboSanPham
            // 
            cboSanPham.Location = new Point(115, 32);
            cboSanPham.Size = new Size(300, 28);
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            cboSanPham.Name = "cboSanPham";
            cboSanPham.TabIndex = 10;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Text = "Số lượng:";
            lblSoLuong.Location = new Point(15, 75);
            lblSoLuong.AutoSize = true;
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.TabIndex = 11;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(115, 72);
            nudSoLuong.Size = new Size(120, 27);
            nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.TabIndex = 12;
            // 
            // lblGiaNhap
            // 
            lblGiaNhap.Text = "Giá nhập:";
            lblGiaNhap.Location = new Point(250, 75);
            lblGiaNhap.AutoSize = true;
            lblGiaNhap.Name = "lblGiaNhap";
            lblGiaNhap.TabIndex = 13;
            // 
            // nudGiaNhap
            // 
            nudGiaNhap.Location = new Point(330, 72);
            nudGiaNhap.Size = new Size(150, 27);
            nudGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudGiaNhap.ThousandsSeparator = true;
            nudGiaNhap.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudGiaNhap.Name = "nudGiaNhap";
            nudGiaNhap.TabIndex = 14;
            // 
            // btnThemDong
            // 
            btnThemDong.Text = "Thêm dòng";
            btnThemDong.Location = new Point(425, 28);
            btnThemDong.Size = new Size(120, 36);
            btnThemDong.Click += btnThemDong_Click;
            btnThemDong.Name = "btnThemDong";
            btnThemDong.TabIndex = 15;
            // 
            // dgvDongMoi
            // 
            dgvDongMoi.Location = new Point(15, 115);
            dgvDongMoi.Size = new Size(530, 250);
            dgvDongMoi.AllowUserToAddRows = false;
            dgvDongMoi.AllowUserToDeleteRows = false;
            dgvDongMoi.ReadOnly = true;
            dgvDongMoi.MultiSelect = false;
            dgvDongMoi.RowHeadersWidth = 30;
            dgvDongMoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDongMoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDongMoi.BackgroundColor = SystemColors.Window;
            dgvDongMoi.Name = "dgvDongMoi";
            dgvDongMoi.TabIndex = 16;
            // 
            // btnXoaDong
            // 
            btnXoaDong.Text = "Xóa dòng";
            btnXoaDong.Location = new Point(15, 375);
            btnXoaDong.Size = new Size(110, 36);
            btnXoaDong.Click += btnXoaDong_Click;
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.TabIndex = 17;
            // 
            // lblTongTien
            // 
            lblTongTien.Text = "Tổng tiền: 0 đ";
            lblTongTien.Location = new Point(300, 382);
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.TabIndex = 18;
            // 
            // lblGhiChu
            // 
            lblGhiChu.Text = "Ghi chú:";
            lblGhiChu.Location = new Point(15, 428);
            lblGhiChu.AutoSize = true;
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.TabIndex = 19;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(115, 425);
            txtGhiChu.Size = new Size(430, 27);
            txtGhiChu.MaxLength = 255;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.TabIndex = 20;
            // 
            // btnLuuPhieu
            // 
            btnLuuPhieu.Text = "Lưu phiếu";
            btnLuuPhieu.Location = new Point(425, 468);
            btnLuuPhieu.Size = new Size(120, 36);
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            btnLuuPhieu.Name = "btnLuuPhieu";
            btnLuuPhieu.TabIndex = 21;
            // 
            // btnDong
            // 
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(1040, 588);
            btnDong.Size = new Size(120, 36);
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.Click += btnDong_Click;
            btnDong.Name = "btnDong";
            btnDong.TabIndex = 22;
            // 
            // PhieuNhapForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 640);
            Controls.Add(lblTieuDe);
            Controls.Add(lblNgay);
            Controls.Add(dtpNgay);
            Controls.Add(lblDsPhieu);
            Controls.Add(dgvPhieuNhap);
            Controls.Add(lblChiTiet);
            Controls.Add(dgvChiTiet);
            Controls.Add(btnXoaPhieu);
            Controls.Add(grpLapPhieu);
            Controls.Add(btnDong);
            Load += PhieuNhapForm_Load;
            Name = "PhieuNhapForm";
            Text = "Phiếu nhập hàng";
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDongMoi).EndInit();
            grpLapPhieu.ResumeLayout(false);
            grpLapPhieu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblNgay;
        private DateTimePicker dtpNgay;
        private Label lblDsPhieu;
        private DataGridView dgvPhieuNhap;
        private Label lblChiTiet;
        private DataGridView dgvChiTiet;
        private Button btnXoaPhieu;
        private GroupBox grpLapPhieu;
        private Label lblSanPham;
        private ComboBox cboSanPham;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Label lblGiaNhap;
        private NumericUpDown nudGiaNhap;
        private Button btnThemDong;
        private DataGridView dgvDongMoi;
        private Button btnXoaDong;
        private Label lblTongTien;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Button btnLuuPhieu;
        private Button btnDong;
    }
}
