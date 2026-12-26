using Microsoft.Extensions.DependencyInjection;
using QuanLySanPham.Business;
using QuanLySanPham.Business.Implements;
using QuanLySanPham.DataAccess;
using QuanLySanPham.DataAccess.Implementations;
using QuanLySanPham.View.Forms;

namespace QuanLySanPham
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 1) Đăng ký các dịch vụ vào DI container
            var services = new ServiceCollection();

            // ----- Data access layer -----
            // Factory tạo DbContext mới cho mỗi thao tác (đọc connection string trong AppDbContext.OnConfiguring)
            services.AddDbContextFactory<AppDbContext>();
            services.AddScoped<ILoaiHangDAO, LoaiHangDAO>();
            services.AddScoped<ISanPhamDAO, SanPhamDAO>();
            services.AddScoped<ITaiKhoanDAO, TaiKhoanDAO>();
            services.AddScoped<IPhieuNhapDAO, PhieuNhapDAO>();

            // ----- Business layer -----
            services.AddScoped<ILoaiHangService, LoaiHangService>();
            services.AddScoped<ISanPhamService, SanPhamService>();
            services.AddScoped<ITaiKhoanService, TaiKhoanService>();
            services.AddScoped<IPhieuNhapService, PhieuNhapService>();
            services.AddScoped<IThongKeService, ThongKeService>();

            // ----- Forms ----- (Transient: mỗi lần mở là một form mới)
            services.AddTransient<DangNhapForm>();
            services.AddTransient<LoaiHangForm>();
            services.AddTransient<SanPhamForm>();
            services.AddTransient<PhieuNhapForm>();
            services.AddTransient<ThongKeForm>();

            // Form chính MDI
            services.AddScoped<MainForm>();

            var provider = services.BuildServiceProvider();

            // 2) Khởi tạo cấu hình WinForms
            ApplicationConfiguration.Initialize();

            // 3) Chạy form chính lấy từ DI
            Application.Run(provider.GetRequiredService<MainForm>());
        }
    }
}
