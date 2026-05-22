namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models
{
    public class CartItem
    {
        public int MaSanPham { get; set; }

        // Dùng string? để báo với compiler rằng tên có thể tạm thời null
        // hoặc gán string.Empty để tránh lỗi cảnh báo constructor
        public string TenSanPham { get; set; } = string.Empty;

        public string? HinhAnh { get; set; }

        public decimal Gia { get; set; }

        public int SoLuong { get; set; }

        // Thuật thức tính toán tự động
        public decimal ThanhTien => SoLuong * Gia;
    }
}