namespace QuanLySanPham.View.Forms
{
    partial class DangNhapForm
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
            lblTenDN = new Label();
            txtTenDN = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            chkHienMatKhau = new CheckBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblTieuDe.Location = new Point(90, 20);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.SteelBlue;
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 0;
            // 
            // lblTenDN
            // 
            lblTenDN.Text = "Tên đăng nhập:";
            lblTenDN.Location = new Point(30, 80);
            lblTenDN.AutoSize = true;
            lblTenDN.Name = "lblTenDN";
            lblTenDN.TabIndex = 1;
            // 
            // txtTenDN
            // 
            txtTenDN.Location = new Point(160, 77);
            txtTenDN.Size = new Size(220, 27);
            txtTenDN.Name = "txtTenDN";
            txtTenDN.TabIndex = 2;
            // 
            // lblMatKhau
            // 
            lblMatKhau.Text = "Mật khẩu:";
            lblMatKhau.Location = new Point(30, 125);
            lblMatKhau.AutoSize = true;
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.TabIndex = 3;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(160, 122);
            txtMatKhau.Size = new Size(220, 27);
            txtMatKhau.UseSystemPasswordChar = true;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.TabIndex = 4;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.Location = new Point(160, 158);
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.TabIndex = 5;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Location = new Point(160, 200);
            btnDangNhap.Size = new Size(105, 36);
            btnDangNhap.Click += btnDangNhap_Click;
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.TabIndex = 6;
            // 
            // btnThoat
            // 
            btnThoat.Text = "Thoát";
            btnThoat.Location = new Point(275, 200);
            btnThoat.Size = new Size(105, 36);
            btnThoat.DialogResult = DialogResult.Cancel;
            btnThoat.Name = "btnThoat";
            btnThoat.TabIndex = 7;
            // 
            // errorProvider1
            // 
            // 
            // DangNhapForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 260);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTenDN);
            Controls.Add(txtTenDN);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(chkHienMatKhau);
            Controls.Add(btnDangNhap);
            Controls.Add(btnThoat);
            AcceptButton = btnDangNhap;
            CancelButton = btnThoat;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "DangNhapForm";
            Text = "Đăng nhập";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTenDN;
        private TextBox txtTenDN;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;
        private ErrorProvider errorProvider1;
    }
}
