using System;
using System.Collections.Generic;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class LienHe
{
    public int MaLienHe { get; set; }

    public string? HoTen { get; set; }

    public string? Email { get; set; }

    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public DateTime? NgayGui { get; set; }

    public bool? DaTraLoi { get; set; }
}
