using Microsoft.EntityFrameworkCore;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess.Implementations
{
    public class LoaiHangDAO : ILoaiHangDAO
    {
        // Mỗi hàm tạo DbContext riêng từ factory: an toàn khi nhiều form cùng gọi async
        private readonly IDbContextFactory<AppDbContext> _factory;
        public LoaiHangDAO(IDbContextFactory<AppDbContext> factory) { _factory = factory; }

        public async Task<List<LoaiHang>> GetAllAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.LoaiHangs.AsNoTracking().OrderBy(l => l.TenLoai).ToListAsync();
        }

        public async Task<List<LoaiHang>> SearchAsync(string tuKhoa)
        {
            await using var db = await _factory.CreateDbContextAsync();
            IQueryable<LoaiHang> q = db.LoaiHangs.AsNoTracking();

            // Ô tìm để trống thì bỏ qua điều kiện, lấy tất cả
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                q = q.Where(l => l.TenLoai.Contains(tuKhoa));

            return await q.OrderBy(l => l.TenLoai).ToListAsync();
        }

        public async Task AddAsync(LoaiHang lh)
        {
            await using var db = await _factory.CreateDbContextAsync();
            db.LoaiHangs.Add(lh);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(LoaiHang lh)
        {
            await using var db = await _factory.CreateDbContextAsync();
            db.LoaiHangs.Update(lh);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int maLoai)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var lh = await db.LoaiHangs.FindAsync(maLoai);
            if (lh == null) return;
            db.LoaiHangs.Remove(lh);
            await db.SaveChangesAsync();
        }

        public async Task<bool> CoSanPhamAsync(int maLoai)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.SanPhams.AnyAsync(sp => sp.MaLoai == maLoai);
        }
    }
}
