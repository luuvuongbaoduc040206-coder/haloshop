using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Thêm thư viện này để Validation

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class DonHang
{
    [Key]
    public int MaDonHang { get; set; }

    [Display(Name = "Ngày đặt")]
    public DateTime? NgayDat { get; set; }

    [Display(Name = "Trạng thái")]
    public string? TrangThai { get; set; }

    [Display(Name = "Tổng tiền")]
    public decimal? TongTien { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận")]
    [Display(Name = "Họ tên người nhận")]
    public string? HoTenNguoiNhan { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Display(Name = "Số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string? SdtnguoiNhan { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    [Display(Name = "Địa chỉ giao hàng")]
    public string? DiaChiGiaoHang { get; set; }

    [Display(Name = "Ghi chú")]
    public string? GhiChu { get; set; }

    // --- CỘT MỚI THÊM ĐỂ LƯU HÌNH THỨC THANH TOÁN ---
    [Display(Name = "Hình thức thanh toán")]
    public string? HinhThucThanhToan { get; set; } 
    // -----------------------------------------------

    public int? MaNguoiDung { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}