namespace QuanLySanPham.View.Forms
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuLoaiHang = new ToolStripMenuItem();
            mnuSanPham = new ToolStripMenuItem();
            mnuNghiepVu = new ToolStripMenuItem();
            mnuPhieuNhap = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuBaoCao });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Size = new Size(1200, 28);
            menuStrip1.Name = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.Text = "&Hệ thống";
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuSep1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            mnuDangNhap.Name = "mnuDangNhap";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            mnuDangXuat.Name = "mnuDangXuat";
            // 
            // mnuSep1
            // 
            mnuSep1.Name = "mnuSep1";
            // 
            // mnuThoat
            // 
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            mnuThoat.Name = "mnuThoat";
            // 
            // mnuDanhMuc
            // 
            mnuDanhMuc.Text = "&Danh mục";
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiHang, mnuSanPham });
            mnuDanhMuc.Name = "mnuDanhMuc";
            // 
            // mnuLoaiHang
            // 
            mnuLoaiHang.Text = "Loại hàng";
            mnuLoaiHang.Click += mnuLoaiHang_Click;
            mnuLoaiHang.Name = "mnuLoaiHang";
            // 
            // mnuSanPham
            // 
            mnuSanPham.Text = "Sản phẩm";
            mnuSanPham.Click += mnuSanPham_Click;
            mnuSanPham.Name = "mnuSanPham";
            // 
            // mnuNghiepVu
            // 
            mnuNghiepVu.Text = "&Nghiệp vụ";
            mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { mnuPhieuNhap });
            mnuNghiepVu.Name = "mnuNghiepVu";
            // 
            // mnuPhieuNhap
            // 
            mnuPhieuNhap.Text = "Phiếu nhập hàng";
            mnuPhieuNhap.Click += mnuPhieuNhap_Click;
            mnuPhieuNhap.Name = "mnuPhieuNhap";
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.Text = "&Báo cáo";
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe });
            mnuBaoCao.Name = "mnuBaoCao";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Text = "Thống kê";
            mnuThongKe.Click += mnuThongKe_Click;
            mnuThongKe.Name = "mnuThongKe";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai });
            statusStrip1.Location = new Point(0, 694);
            statusStrip1.Size = new Size(1200, 26);
            statusStrip1.Name = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Text = "Chưa đăng nhập";
            lblTrangThai.Name = "lblTrangThai";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 720);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            Shown += MainForm_Shown;
            FormClosing += MainForm_FormClosing;
            Name = "MainForm";
            Text = "Quản lý sản phẩm theo loại hàng";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripSeparator mnuSep1;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuLoaiHang;
        private ToolStripMenuItem mnuSanPham;
        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem mnuPhieuNhap;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKe;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
    }
}
