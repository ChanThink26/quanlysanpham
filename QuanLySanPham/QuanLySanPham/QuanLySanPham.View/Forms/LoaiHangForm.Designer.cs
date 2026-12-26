namespace QuanLySanPham.View.Forms
{
    partial class LoaiHangForm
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
            dgvLoaiHang = new DataGridView();
            grpThongTin = new GroupBox();
            lblMaLoai = new Label();
            txtMaLoai = new TextBox();
            lblTenLoai = new Label();
            txtTenLoai = new TextBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnDong = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            btnTatCa = new Button();
            lblSoLoai = new Label();
            errorProvider1 = new ErrorProvider(components);
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Text = "DANH MỤC LOẠI HÀNG";
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.SteelBlue;
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 0;
            // 
            // dgvLoaiHang
            // 
            dgvLoaiHang.Location = new Point(20, 95);
            dgvLoaiHang.Size = new Size(440, 315);
            dgvLoaiHang.AllowUserToAddRows = false;
            dgvLoaiHang.AllowUserToDeleteRows = false;
            dgvLoaiHang.ReadOnly = true;
            dgvLoaiHang.MultiSelect = false;
            dgvLoaiHang.RowHeadersWidth = 30;
            dgvLoaiHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiHang.BackgroundColor = SystemColors.Window;
            dgvLoaiHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLoaiHang.SelectionChanged += dgvLoaiHang_SelectionChanged;
            dgvLoaiHang.Name = "dgvLoaiHang";
            dgvLoaiHang.TabIndex = 1;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaLoai);
            grpThongTin.Controls.Add(txtMaLoai);
            grpThongTin.Controls.Add(lblTenLoai);
            grpThongTin.Controls.Add(txtTenLoai);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtMoTa);
            grpThongTin.Text = "Thông tin loại hàng";
            grpThongTin.Location = new Point(475, 55);
            grpThongTin.Size = new Size(325, 230);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpThongTin.Name = "grpThongTin";
            grpThongTin.TabIndex = 2;
            // 
            // lblMaLoai
            // 
            lblMaLoai.Text = "Mã loại:";
            lblMaLoai.Location = new Point(15, 35);
            lblMaLoai.AutoSize = true;
            lblMaLoai.Name = "lblMaLoai";
            lblMaLoai.TabIndex = 3;
            // 
            // txtMaLoai
            // 
            txtMaLoai.Location = new Point(105, 32);
            txtMaLoai.Size = new Size(200, 27);
            txtMaLoai.ReadOnly = true;
            txtMaLoai.Name = "txtMaLoai";
            txtMaLoai.TabIndex = 4;
            // 
            // lblTenLoai
            // 
            lblTenLoai.Text = "Tên loại:";
            lblTenLoai.Location = new Point(15, 75);
            lblTenLoai.AutoSize = true;
            lblTenLoai.Name = "lblTenLoai";
            lblTenLoai.TabIndex = 5;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(105, 72);
            txtTenLoai.Size = new Size(200, 27);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.TabIndex = 6;
            // 
            // lblMoTa
            // 
            lblMoTa.Text = "Mô tả:";
            lblMoTa.Location = new Point(15, 115);
            lblMoTa.AutoSize = true;
            lblMoTa.Name = "lblMoTa";
            lblMoTa.TabIndex = 7;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(105, 112);
            txtMoTa.Size = new Size(200, 95);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.TabIndex = 8;
            // 
            // btnThem
            // 
            btnThem.Text = "Thêm";
            btnThem.Location = new Point(475, 300);
            btnThem.Size = new Size(100, 36);
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.Click += btnThem_Click;
            btnThem.Name = "btnThem";
            btnThem.TabIndex = 9;
            // 
            // btnSua
            // 
            btnSua.Text = "Sửa";
            btnSua.Location = new Point(587, 300);
            btnSua.Size = new Size(100, 36);
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.Click += btnSua_Click;
            btnSua.Name = "btnSua";
            btnSua.TabIndex = 10;
            // 
            // btnXoa
            // 
            btnXoa.Text = "Xóa";
            btnXoa.Location = new Point(700, 300);
            btnXoa.Size = new Size(100, 36);
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.Click += btnXoa_Click;
            btnXoa.Name = "btnXoa";
            btnXoa.TabIndex = 11;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Location = new Point(475, 345);
            btnLamMoi.Size = new Size(100, 36);
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Click += btnLamMoi_Click;
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.TabIndex = 12;
            // 
            // btnDong
            // 
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(700, 404);
            btnDong.Size = new Size(100, 36);
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.Click += btnDong_Click;
            btnDong.Name = "btnDong";
            btnDong.TabIndex = 13;
            // 
            // lblTimKiem
            // 
            lblTimKiem.Text = "Tìm theo tên:";
            lblTimKiem.Location = new Point(20, 62);
            lblTimKiem.AutoSize = true;
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.TabIndex = 14;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(125, 59);
            txtTimKiem.Size = new Size(165, 27);
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.TabIndex = 15;
            // 
            // btnTim
            // 
            btnTim.Text = "Tìm";
            btnTim.Location = new Point(300, 56);
            btnTim.Size = new Size(70, 32);
            btnTim.Click += btnTim_Click;
            btnTim.Name = "btnTim";
            btnTim.TabIndex = 16;
            // 
            // btnTatCa
            // 
            btnTatCa.Text = "Tất cả";
            btnTatCa.Location = new Point(380, 56);
            btnTatCa.Size = new Size(80, 32);
            btnTatCa.Click += btnTatCa_Click;
            btnTatCa.Name = "btnTatCa";
            btnTatCa.TabIndex = 17;
            // 
            // lblSoLoai
            // 
            lblSoLoai.Text = "Tổng số: 0 loại";
            lblSoLoai.Location = new Point(20, 420);
            lblSoLoai.AutoSize = true;
            lblSoLoai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSoLoai.Name = "lblSoLoai";
            lblSoLoai.TabIndex = 18;
            // 
            // errorProvider1
            // 
            // 
            // LoaiHangForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 460);
            Controls.Add(lblTieuDe);
            Controls.Add(dgvLoaiHang);
            Controls.Add(grpThongTin);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnDong);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(btnTatCa);
            Controls.Add(lblSoLoai);
            Load += LoaiHangForm_Load;
            Name = "LoaiHangForm";
            Text = "Quản lý loại hàng";
            ((System.ComponentModel.ISupportInitialize)dgvLoaiHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private DataGridView dgvLoaiHang;
        private GroupBox grpThongTin;
        private Label lblMaLoai;
        private TextBox txtMaLoai;
        private Label lblTenLoai;
        private TextBox txtTenLoai;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnDong;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Button btnTatCa;
        private Label lblSoLoai;
        private ErrorProvider errorProvider1;
    }
}
