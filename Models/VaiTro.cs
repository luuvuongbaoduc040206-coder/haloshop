using System;
using System.Collections.Generic;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class VaiTro
{
    public int MaVaiTro { get; set; }

    public string TenVaiTro { get; set; } = null!;

    public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
}
