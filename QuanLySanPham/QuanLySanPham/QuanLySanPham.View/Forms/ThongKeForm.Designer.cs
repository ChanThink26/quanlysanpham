namespace QuanLySanPham.View.Forms
{
    partial class ThongKeForm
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
            lblLoaiThongKe = new Label();
            cboLoaiThongKe = new ComboBox();
            lblThamSo = new Label();
            nudThamSo = new NumericUpDown();
            btnXem = new Button();
            dgvKetQua = new DataGridView();
            lblTongCong = new Label();
            btnIn = new Button();
            btnXuatCSV = new Button();
            btnDong = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            saveFileDialog1 = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)nudThamSo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.Text = "THỐNG KÊ - BÁO CÁO";
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.SteelBlue;
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 0;
            // 
            // lblLoaiThongKe
            // 
            lblLoaiThongKe.Text = "Loại thống kê:";
            lblLoaiThongKe.Location = new Point(20, 68);
            lblLoaiThongKe.AutoSize = true;
            lblLoaiThongKe.Name = "lblLoaiThongKe";
            lblLoaiThongKe.TabIndex = 1;
            // 
            // cboLoaiThongKe
            // 
            cboLoaiThongKe.Location = new Point(140, 65);
            cboLoaiThongKe.Size = new Size(280, 28);
            cboLoaiThongKe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiThongKe.SelectedIndexChanged += cboLoaiThongKe_SelectedIndexChanged;
            cboLoaiThongKe.Items.AddRange(new object[] { "Số SP và giá trị tồn theo loại hàng", "Sản phẩm sắp hết hàng", "Top sản phẩm giá cao nhất" });
            cboLoaiThongKe.Name = "cboLoaiThongKe";
            cboLoaiThongKe.TabIndex = 2;
            // 
            // lblThamSo
            // 
            lblThamSo.Text = "Ngưỡng / Số lượng:";
            lblThamSo.Location = new Point(440, 68);
            lblThamSo.AutoSize = true;
            lblThamSo.Name = "lblThamSo";
            lblThamSo.TabIndex = 3;
            // 
            // nudThamSo
            // 
            nudThamSo.Location = new Point(585, 65);
            nudThamSo.Size = new Size(90, 27);
            nudThamSo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudThamSo.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudThamSo.Value = new decimal(new int[] { 10, 0, 0, 0 });
            nudThamSo.Name = "nudThamSo";
            nudThamSo.TabIndex = 4;
            // 
            // btnXem
            // 
            btnXem.Text = "Xem";
            btnXem.Location = new Point(695, 60);
            btnXem.Size = new Size(100, 36);
            btnXem.Click += btnXem_Click;
            btnXem.Name = "btnXem";
            btnXem.TabIndex = 5;
            // 
            // dgvKetQua
            // 
            dgvKetQua.Location = new Point(20, 110);
            dgvKetQua.Size = new Size(910, 400);
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.RowHeadersWidth = 30;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.BackgroundColor = SystemColors.Window;
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.TabIndex = 6;
            // 
            // lblTongCong
            // 
            lblTongCong.Text = "";
            lblTongCong.Location = new Point(20, 530);
            lblTongCong.AutoSize = true;
            lblTongCong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongCong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongCong.Name = "lblTongCong";
            lblTongCong.TabIndex = 7;
            // 
            // btnIn
            // 
            btnIn.Text = "In báo cáo";
            btnIn.Location = new Point(610, 522);
            btnIn.Size = new Size(100, 36);
            btnIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnIn.Click += btnIn_Click;
            btnIn.Name = "btnIn";
            btnIn.TabIndex = 8;
            // 
            // btnXuatCSV
            // 
            btnXuatCSV.Text = "Xuất CSV";
            btnXuatCSV.Location = new Point(720, 522);
            btnXuatCSV.Size = new Size(100, 36);
            btnXuatCSV.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXuatCSV.Click += btnXuatCSV_Click;
            btnXuatCSV.Name = "btnXuatCSV";
            btnXuatCSV.TabIndex = 9;
            // 
            // btnDong
            // 
            btnDong.Text = "Đóng";
            btnDong.Location = new Point(830, 522);
            btnDong.Size = new Size(100, 36);
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.Click += btnDong_Click;
            btnDong.Name = "btnDong";
            btnDong.TabIndex = 10;
            // 
            // printDocument1
            // 
            printDocument1.BeginPrint += printDocument1_BeginPrint;
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.Document = printDocument1;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = "CSV (*.csv)|*.csv";
            saveFileDialog1.FileName = "BaoCao.csv";
            // 
            // ThongKeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 580);
            Controls.Add(lblTieuDe);
            Controls.Add(lblLoaiThongKe);
            Controls.Add(cboLoaiThongKe);
            Controls.Add(lblThamSo);
            Controls.Add(nudThamSo);
            Controls.Add(btnXem);
            Controls.Add(dgvKetQua);
            Controls.Add(lblTongCong);
            Controls.Add(btnIn);
            Controls.Add(btnXuatCSV);
            Controls.Add(btnDong);
            Load += ThongKeForm_Load;
            Name = "ThongKeForm";
            Text = "Thống kê - Báo cáo";
            ((System.ComponentModel.ISupportInitialize)nudThamSo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblLoaiThongKe;
        private ComboBox cboLoaiThongKe;
        private Label lblThamSo;
        private NumericUpDown nudThamSo;
        private Button btnXem;
        private DataGridView dgvKetQua;
        private Label lblTongCong;
        private Button btnIn;
        private Button btnXuatCSV;
        private Button btnDong;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
