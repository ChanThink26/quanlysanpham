using Microsoft.EntityFrameworkCore;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess.Implementations
{
    public class SanPhamDAO : ISanPhamDAO
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public SanPhamDAO(IDbContextFactory<AppDbContext> factory) { _factory = factory; }

        public Task<List<SanPham>> GetAllAsync() => SearchAsync("", null);

        public async Task<List<SanPham>> SearchAsync(string tuKhoa, int? maLoai)
        {
            await using var db = await _factory.CreateDbContextAsync();
            // Include: lấy kèm dữ liệu bảng LoaiHang (JOIN) để hiện tên loại
            IQueryable<SanPham> q = db.SanPhams.AsNoTracking().Include(sp => sp.LoaiHang);

            if (maLoai.HasValue)
                q = q.Where(sp => sp.MaLoai == maLoai.Value);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                q = q.Where(sp => sp.MaSP.Contains(tuKhoa) || sp.TenSP.Contains(tuKhoa));

            return await q.OrderBy(sp => sp.MaSP).ToListAsync();
        }

        public async Task<bool> ExistsAsync(string maSP)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.SanPhams.AnyAsync(sp => sp.MaSP == maSP);
        }

        public async Task<bool> CoPhieuNhapAsync(string maSP)
        {
            await using var db = await _factory.CreateDbContextAsync();
            return await db.ChiTietPhieuNhaps.AnyAsync(ct => ct.MaSP == maSP);
        }

        public async Task AddAsync(SanPham sp)
        {
            await using var db = await _factory.CreateDbContextAsync();
            db.SanPhams.Add(sp);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(SanPham sp)
        {
            await using var db = await _factory.CreateDbContextAsync();
            db.SanPhams.Update(sp);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(string maSP)
        {
            await using var db = await _factory.CreateDbContextAsync();
            var sp = await db.SanPhams.FindAsync(maSP);
            if (sp == null) return;
            db.SanPhams.Remove(sp);
            await db.SaveChangesAsync();
        }
    }
}
