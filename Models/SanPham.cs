using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models
{
    [Table("SanPham")]
    public partial class SanPham
    {
        public SanPham()
        {
            // Khởi tạo để tránh lỗi NullReferenceException khi dùng .Add() hoặc .Count()
            BinhLuans = new HashSet<BinhLuan>();
            ChiTietDonHangs = new HashSet<ChiTietDonHang>();
            NgayTao = DateTime.Now;
        }

        [Key]
        [Display(Name = "Mã sản phẩm")]
        public int MaSanPham { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(255)]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = null!;

        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18, 0)")] 
        [Display(Name = "Giá bán")]
        public decimal Gia { get; set; } // Sửa dòng này thành không dấu ?

        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Giá khuyến mãi")]
        public decimal? GiaGiam { get; set; }

        [Display(Name = "Số lượng tồn")]
        public int SoLuongTon { get; set; } = 0; // Bỏ dấu ? và gán mặc định = 0

        [Display(Name = "Hình ảnh")]
        public string? HinhAnh { get; set; }

        [Display(Name = "Mô tả ngắn")]
        public string? MoTaShort { get; set; }

        // --- DỮ LIỆU HTML GAMING SẼ ĐỔ VÀO ĐÂY ---
        [Display(Name = "Mô tả chi tiết")]
        public string? MoTa { get; set; } 

        [Display(Name = "Mô tả đầy đủ")]
        public string? MoTaFull { get; set; }

        [Display(Name = "Hệ máy")]
        public string? HeMay { get; set; }

        [Display(Name = "Thể loại")]
        public string? TheLoai { get; set; }

        [Display(Name = "Nhà sản xuất")]
        public string? NhaSanXuat { get; set; }

        [Display(Name = "Tình trạng")]
        public string? TinhTrang { get; set; }

        [Display(Name = "Mã loại")]
        public int? MaLoai { get; set; }

        [Display(Name = "Ngày tạo")]
        [DataType(DataType.DateTime)]
        public DateTime? NgayTao { get; set; }

        // --- CÁC MỐI QUAN HỆ (NAVIGATION PROPERTIES) ---

        [Display(Name = "Danh sách bình luận")]
        public virtual ICollection<BinhLuan> BinhLuans { get; set; }

        [Display(Name = "Chi tiết đơn hàng")]
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; }

        [ForeignKey("MaLoai")]
        [Display(Name = "Loại hàng")]
        public virtual LoaiHang? MaLoaiNavigation { get; set; }
        
    }
}