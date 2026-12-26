using System.Configuration;
using Microsoft.EntityFrameworkCore;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess
{
    public class AppDbContext : DbContext
    {
        public DbSet<LoaiHang> LoaiHangs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }

        public AppDbContext() { }                                              // dùng cho lệnh migration
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }  // dùng cho DI

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured) return;

            // Lúc chạy app: đọc từ App.config. Lúc chạy lệnh migration, công cụ ef không đọc được
            // App.config nên dùng chuỗi dự phòng bên dưới (nhớ sửa Pwd cho khớp máy bạn).
            string cs = ConfigurationManager.ConnectionStrings["QLSPConnection"]?.ConnectionString
                        ?? "Server=localhost;Port=3306;Database=QuanLySanPham;Uid=root;Pwd=;";

            // Ghi cố định phiên bản để tạo migration không cần kết nối DB; chạy được với MySQL 5.7/8 và MariaDB (XAMPP)
            optionsBuilder.UseMySql(cs, new MySqlServerVersion(new Version(8, 0, 0)));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Khóa chính 2 cột cho bảng chi tiết
            modelBuilder.Entity<ChiTietPhieuNhap>().HasKey(ct => new { ct.MaPN, ct.MaSP });

            // Xóa phiếu thì xóa luôn chi tiết; không cho xóa sản phẩm/loại hàng/tài khoản đang được dùng
            modelBuilder.Entity<ChiTietPhieuNhap>().HasOne(ct => ct.PhieuNhap).WithMany(pn => pn.ChiTiets)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ChiTietPhieuNhap>().HasOne(ct => ct.SanPham).WithMany()
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SanPham>().HasOne(sp => sp.LoaiHang).WithMany(lh => lh.SanPhams)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<PhieuNhap>().HasOne(pn => pn.TaiKhoan).WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // ===== Dữ liệu mẫu =====
            // Mật khẩu = SHA256("123456"), khớp với TaiKhoanService.BamMatKhau
            const string mk123456 = "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92";
            modelBuilder.Entity<TaiKhoan>().HasData(
                new TaiKhoan { TenDN = "admin", MatKhau = mk123456, HoTen = "Quản trị viên", QuyenHan = "Admin" },
                new TaiKhoan { TenDN = "nhanvien", MatKhau = mk123456, HoTen = "Nhân viên kho", QuyenHan = "NhanVien" });

            modelBuilder.Entity<LoaiHang>().HasData(
                new LoaiHang { MaLoai = 1, TenLoai = "Đồ uống", MoTa = "Nước ngọt, nước suối, sữa" },
                new LoaiHang { MaLoai = 2, TenLoai = "Bánh kẹo", MoTa = "Bánh, kẹo, snack" },
                new LoaiHang { MaLoai = 3, TenLoai = "Gia vị", MoTa = "Nước mắm, dầu ăn, đường" });

            modelBuilder.Entity<SanPham>().HasData(
                new SanPham { MaSP = "SP001", TenSP = "Coca Cola lon 330ml", DonGia = 10000, SoLuong = 120, DonVi = "Chai", MaLoai = 1 },
                new SanPham { MaSP = "SP002", TenSP = "Nước suối Aquafina 500ml", DonGia = 5000, SoLuong = 8, DonVi = "Chai", MaLoai = 1 },
                new SanPham { MaSP = "SP003", TenSP = "Sữa tươi Vinamilk 1L", DonGia = 32000, SoLuong = 40, DonVi = "Hộp", MaLoai = 1 },
                new SanPham { MaSP = "SP004", TenSP = "Bánh Chocopie hộp 12", DonGia = 55000, SoLuong = 25, DonVi = "Hộp", MaLoai = 2 },
                new SanPham { MaSP = "SP005", TenSP = "Snack Oishi 40g", DonGia = 6000, SoLuong = 5, DonVi = "Gói", MaLoai = 2 },
                new SanPham { MaSP = "SP006", TenSP = "Nước mắm Nam Ngư 500ml", DonGia = 38000, SoLuong = 30, DonVi = "Chai", MaLoai = 3 },
                new SanPham { MaSP = "SP007", TenSP = "Dầu ăn Neptune 1L", DonGia = 52000, SoLuong = 3, DonVi = "Chai", MaLoai = 3 });
        }
    }
}
