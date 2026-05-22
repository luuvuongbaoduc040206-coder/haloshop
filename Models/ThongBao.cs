using System;
using System.Collections.Generic;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models
{
    public partial class ThongBao
    {
        public int MaThongBao { get; set; }
        public int? MaNguoiDung { get; set; }
        public string? NoiDung { get; set; }
        public DateTime? NgayTao { get; set; }
        public bool? IsRead { get; set; }

        public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
        public int? MaSanPham { get; set; }
    }
}