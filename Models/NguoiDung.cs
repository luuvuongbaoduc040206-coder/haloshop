using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class NguoiDung
{
    [Key]
    public int MaNguoiDung { get; set; }

    [Display(Name = "Tài khoản")]
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [StringLength(50, ErrorMessage = "Tên đăng nhập không quá 50 ký tự")]
    public string TenDangNhap { get; set; } = null!;

    [Display(Name = "Mật khẩu")]
    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    public string MatKhau { get; set; } = null!;

    [NotMapped] 
    [Display(Name = "Xác nhận mật khẩu")]
    [DataType(DataType.Password)]
    [Compare("MatKhau", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string? ConfirmPassword { get; set; } 

    [Display(Name = "Họ tên")]
    [Required(ErrorMessage = "Họ tên không được để trống")]
    public string? HoTen { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string? Email { get; set; }

    [Display(Name = "Số điện thoại")]
    [RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng số 0 và có 10-11 số")]
    public string? SoDienThoai { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? DiaChi { get; set; }

    // --- THÊM THUỘC TÍNH AVATAR VÀO ĐÂY ĐỂ HẾT LỖI CS1061 ---
    [Display(Name = "Ảnh đại diện")]
    public string? Avatar { get; set; } 
    // -------------------------------------------------------

    public string? MaOtp { get; set; }
    
    public bool? IsVerified { get; set; } = false;
    
    public DateTime? ThoiGianHetHanOtp { get; set; }
    
    public int? MaVaiTro { get; set; } = 2;
    
    public DateTime? NgayTao { get; set; } = DateTime.Now;
    
    public string? PasswordSalt { get; set; } 

    public virtual ICollection<BinhLuan> BinhLuans { get; set; } = new List<BinhLuan>();
    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
    public virtual VaiTro? MaVaiTroNavigation { get; set; }
}