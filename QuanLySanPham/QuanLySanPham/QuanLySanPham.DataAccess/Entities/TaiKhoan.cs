using System.ComponentModel.DataAnnotations;

namespace QuanLySanPham.DataAccess.Entities
{
    public class TaiKhoan
    {
        [Key, StringLength(50)]
        public string TenDN { get; set; }

        [Required, StringLength(100)]
        public string MatKhau { get; set; }   // chuỗi SHA256 đã băm, không lưu mật khẩu gốc

        [StringLength(100)]
        public string HoTen { get; set; }

        [Required, StringLength(20)]
        public string QuyenHan { get; set; }  // "Admin" hoặc "NhanVien"
    }
}
