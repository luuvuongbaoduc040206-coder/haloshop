using System;
using System.Collections.Generic;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class LoaiHang
{
    public int MaLoai { get; set; }

    public string TenLoai { get; set; } = null!;

    public int? MaLoaiCha { get; set; }

    public virtual ICollection<LoaiHang> InverseMaLoaiChaNavigation { get; set; } = new List<LoaiHang>();

    public virtual LoaiHang? MaLoaiChaNavigation { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
