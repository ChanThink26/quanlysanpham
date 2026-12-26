using System.Security.Cryptography;
using System.Text;
using QuanLySanPham.DataAccess;
using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business.Implements
{
    public class TaiKhoanService : ITaiKhoanService
    {
        private readonly ITaiKhoanDAO _dao;
        public TaiKhoanService(ITaiKhoanDAO dao) { _dao = dao; }

        public async Task<TaiKhoan> DangNhapAsync(string tenDN, string matKhau)
        {
            var tk = await _dao.GetByTenDNAsync(tenDN);
            if (tk == null || tk.MatKhau != BamMatKhau(matKhau)) return null;
            return tk;
        }

        // SHA256, trả về chuỗi hex in hoa (64 ký tự)
        public string BamMatKhau(string matKhau) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(matKhau)));
    }
}
