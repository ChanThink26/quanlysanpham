using System.ComponentModel;

namespace QuanLySanPham.Business.DTO
{
    public class ThongKeLoaiDTO
    {
        [DisplayName("Loại hàng")] public string TenLoai { get; set; }
        [DisplayName("Số sản phẩm")] public int SoSanPham { get; set; }
        [DisplayName("Tổng tồn kho")] public int TongSoLuong { get; set; }
        [DisplayName("Giá trị tồn (đ)")] public decimal TongGiaTri { get; set; }
    }
}
