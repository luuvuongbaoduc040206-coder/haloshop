using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class BinhLuan
{
    [Key]
    public int MaBinhLuan { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung bình luận")]
    [Display(Name = "Nội dung")]
    public string? NoiDung { get; set; }

    [Display(Name = "Ngày gửi")]
    public DateTime? NgayGui { get; set; } = DateTime.Now;

    [Display(Name = "Loại")]
    public string? LoaiBinhLuan { get; set; } // Có thể dùng để phân biệt "Hỏi đáp" hoặc "Đánh giá"

    [Range(1, 5, ErrorMessage = "Vui lòng chọn số sao từ 1 đến 5")]
    [Display(Name = "Số sao")]
    public int? SoSao { get; set; }

    public bool? TrangThai { get; set; } = true; // Mặc định là hiện, Admin có thể ẩn nếu cần

    public int? MaSanPham { get; set; }

    public int? MaNguoiDung { get; set; }

    // Liên kết dữ liệu
    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }

    public virtual SanPham? MaSanPhamNavigation { get; set; }
    [Display(Name = "Phản hồi từ Admin")]
    public string? TraLoi { get; set; }
}