using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Controllers
{
    // Route giúp truy cập nhanh: domain.com/Admin
    [Route("Admin/[action]/{id?}")]
    public class AdminController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        public AdminController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // ========================================================
        // 1. TRANG DASHBOARD CHÍNH - TỔNG QUAN (FIXED)
        // ========================================================
        [Route("/Admin")]
        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            // --- 1. THỐNG KÊ SỐ LIỆU TỔNG QUAN ---
            ViewBag.TongSanPham = await _context.SanPhams.CountAsync();
            ViewBag.TongKhachHang = await _context.NguoiDungs.CountAsync(u => u.MaVaiTro == 2);
            ViewBag.TongDonHang = await _context.DonHangs.CountAsync();
            ViewBag.DonHangMoi = await _context.DonHangs.CountAsync(d => d.TrangThai == "Mới đặt");

            // --- 2. THỐNG KÊ DOANH THU 6 THÁNG GẦN NHẤT (ĐÃ LẤP ĐẦY DỮ LIỆU) ---
            var labels = new List<string>();
            var values = new List<decimal>();

            // Lấy dữ liệu thực tế từ Database trong 6 tháng qua
            var monthlyRevenue = await _context.DonHangs
                .Where(d => d.NgayDat.HasValue && d.NgayDat >= DateTime.Now.AddMonths(-6))
                .GroupBy(d => new { d.NgayDat!.Value.Year, d.NgayDat!.Value.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(d => d.TongTien ?? 0) })
                .ToListAsync();

            // Vòng lặp này giúp biểu đồ không bao giờ bị khuyết tháng
            for (int i = 5; i >= 0; i--)
            {
                var targetDate = DateTime.Now.AddMonths(-i);
                labels.Add($"{targetDate.Month}/{targetDate.Year}");

                // Kiểm tra xem tháng này đã có dữ liệu trong 'monthlyRevenue' chưa
                var dataPoint = monthlyRevenue.FirstOrDefault(m => m.Year == targetDate.Year && m.Month == targetDate.Month);
                values.Add(dataPoint != null ? dataPoint.Total : 0);
            }

            ViewBag.Labels = labels;
            ViewBag.Values = values;

            // --- 3. LẤY 5 SẢN PHẨM MỚI NHẤT ---
            var recentProducts = await _context.SanPhams
                .Include(s => s.MaLoaiNavigation)
                .OrderByDescending(s => s.MaSanPham)
                .Take(5)
                .ToListAsync();
            ViewBag.BinhLuanMoi = await _context.BinhLuans
            .Include(b => b.MaNguoiDungNavigation)
            .Where(b => string.IsNullOrEmpty(b.TraLoi))
            .OrderByDescending(b => b.NgayGui)
            .Take(5)
            .ToListAsync();
            ViewBag.TongDoanhThuThang = await _context.DonHangs
            .Where(d => d.NgayDat.HasValue && 
            d.NgayDat.Value.Month == now.Month && 
            d.NgayDat.Value.Year == now.Year)
            .SumAsync(d => d.TongTien ?? 0);
            return View(recentProducts); 
        }

        // ========================================================
        // 2. QUẢN LÝ SẢN PHẨM - DANH SÁCH
        // ========================================================
        public async Task<IActionResult> SanPham()
        {
            var products = await _context.SanPhams
                .Include(s => s.MaLoaiNavigation)
                .OrderByDescending(s => s.MaSanPham)
                .ToListAsync();
            return View(products);
        }

        // ========================================================
        // 3. THÊM SẢN PHẨM (CREATE)
        // ========================================================
        [HttpGet]
        public IActionResult ThemSanPham()
        {
            ViewBag.MaLoai = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemSanPham(SanPham sp, IFormFile fHinhAnh)
        {
            // Loại bỏ navigation để ModelState hợp lệ
            ModelState.Remove("MaLoaiNavigation");
            ModelState.Remove("HinhAnh"); 

            if (ModelState.IsValid)
            {
                try
                {
                    if (fHinhAnh != null && fHinhAnh.Length > 0)
                    {
                        string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fHinhAnh.FileName);
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            await fHinhAnh.CopyToAsync(stream);
                        }
                        sp.HinhAnh = fileName;
                    }

                    sp.NgayTao = DateTime.Now;
                    _context.Add(sp);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(SanPham));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            }
            
            ViewBag.MaLoai = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }

        // ========================================================
        // 4. SỬA SẢN PHẨM (UPDATE)
        // ========================================================
        [HttpGet]
        public async Task<IActionResult> SuaSanPham(int id)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            ViewBag.MaLoai = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }

       [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> SuaSanPham(int id, SanPham sp, IFormFile? fHinhAnh)
{
    if (id != sp.MaSanPham) return NotFound();

    // 1. Lấy sản phẩm cũ từ DB
    var spInDb = await _context.SanPhams.FindAsync(id);
    if (spInDb == null) return NotFound();

    // 2. Lấy số lượng tồn an toàn (Xử lý lỗi CS8604)
    string? rawValue = Request.Form["SoLuongTon"];
    int soLuongMoi = 0;
    if (!string.IsNullOrEmpty(rawValue))
    {
        int.TryParse(rawValue, out soLuongMoi);
    }

    // 3. Cập nhật các trường thông tin
    spInDb.TenSanPham = sp.TenSanPham;
    spInDb.Gia = sp.Gia;
    spInDb.SoLuongTon = soLuongMoi; 
    spInDb.MaLoai = sp.MaLoai;
    spInDb.MoTa = sp.MoTa;
    spInDb.HeMay = sp.HeMay;
    spInDb.TinhTrang = sp.TinhTrang;

    // 4. Xử lý ảnh (giữ nguyên logic của brother)
    if (fHinhAnh != null && fHinhAnh.Length > 0)
    {
        // Xóa ảnh cũ
        if (!string.IsNullOrEmpty(spInDb.HinhAnh))
        {
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", spInDb.HinhAnh);
            if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
        }
        // Lưu ảnh mới
        string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fHinhAnh.FileName);
        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
        using (var stream = new FileStream(path, FileMode.Create)) { await fHinhAnh.CopyToAsync(stream); }
        spInDb.HinhAnh = fileName;
    }

    // 5. Lưu thay đổi
    try
    {
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(SanPham));
    }
    catch (Exception ex)
    {
        ModelState.AddModelError("", "Lỗi lưu database: " + ex.Message);
    }

    // Nếu có lỗi, load lại danh sách loại hàng và quay về view
    ViewBag.MaLoai = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", sp.MaLoai);
    return View(sp);
}
        // ========================================================
        // 5. XÓA SẢN PHẨM (DELETE)
        // ========================================================
        [HttpPost] // Nên dùng HttpPost để bảo mật hơn cho thao tác xóa
        public async Task<IActionResult> XoaSanPham(int id)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp != null)
            {
                // Xóa file ảnh vật lý trước khi xóa record trong DB
                if (!string.IsNullOrEmpty(sp.HinhAnh))
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", sp.HinhAnh);
                    if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                }

                _context.SanPhams.Remove(sp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(SanPham));
        }

        // ========================================================
        // 6. QUẢN LÝ KHÁCH HÀNG
        // ========================================================
        public async Task<IActionResult> KhachHang()
        {
            var users = await _context.NguoiDungs
                .Where(u => u.MaVaiTro == 2)
                .OrderByDescending(u => u.NgayTao)
                .ToListAsync();
            return View(users);
        }

        // ========================================================
        // 7. QUẢN LÝ ĐƠN HÀNG (MỚI BỔ SUNG)
        // ========================================================
        public async Task<IActionResult> DonHang()
        {
            var orders = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();
            return View(orders);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaNguoiDung(int id)
        {
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user != null)
            {
                // Kiểm tra xem khách hàng có đơn hàng chưa, nếu có thì không nên xóa để tránh lỗi khóa ngoại
                var hasOrders = await _context.DonHangs.AnyAsync(d => d.MaNguoiDung == id);
                if (hasOrders)
                {
                    TempData["Error"] = "Không thể xóa khách hàng này vì họ đã có đơn hàng!";
                    return RedirectToAction(nameof(KhachHang));
                }

                _context.NguoiDungs.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(KhachHang));
        }
        // ========================================================
        // 8. SỬA NGƯỜI DÙNG (CẬP NHẬT THÔNG TIN)
        // ========================================================
        [HttpGet]
        public async Task<IActionResult> SuaNguoiDung(int id)
        {
            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null) return NotFound();
            
            // Ép kiểu nullable bool sang false nếu đang là null
            user.IsVerified ??= false; 
            
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaNguoiDung(int id, NguoiDung user)
        {
            if (id != user.MaNguoiDung) return NotFound();

            var userInDb = await _context.NguoiDungs.FindAsync(id);
            if (userInDb == null) return NotFound();

            // Cập nhật các thông tin
            userInDb.HoTen = user.HoTen;
            userInDb.Email = user.Email;
            userInDb.SoDienThoai = user.SoDienThoai;
            userInDb.IsVerified = user.IsVerified;

            try
            {
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(KhachHang));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
            }

            return View(user);
        }
        // ========================================================
        // 9. XÓA ĐƠN HÀNG (DELETE)
        // ========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaDonHang(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang != null)
            {
                // Xóa chi tiết đơn hàng trước nếu có (tùy vào cấu trúc DB của brother)
                var chiTiet = _context.ChiTietDonHangs.Where(c => c.MaDonHang == id);
                _context.ChiTietDonHangs.RemoveRange(chiTiet);

                _context.DonHangs.Remove(donHang);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa đơn hàng thành công!";
            }
            else
            {
                TempData["Error"] = "Không tìm thấy đơn hàng!";
            }
            return RedirectToAction(nameof(DonHang));
        }
        // ========================================================
        // 10. SỬA TRẠNG THÁI ĐƠN HÀNG
        // ========================================================
        [HttpGet]
        public async Task<IActionResult> SuaDonHang(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();

            return View(donHang);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaDonHang(int id, DonHang dh)
        {
            if (id != dh.MaDonHang) return NotFound();

            var donHangInDb = await _context.DonHangs.FindAsync(id);
            if (donHangInDb == null) return NotFound();

            // Chỉ cập nhật trạng thái (và các trường cần thiết khác)
            donHangInDb.TrangThai = dh.TrangThai;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật trạng thái đơn hàng thành công!";
                return RedirectToAction(nameof(DonHang));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi lưu trạng thái: " + ex.Message);
            }

            return View(dh);
        }
        public async Task<IActionResult> ChiTietDonHang(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.ChiTietDonHangs) // Cần Include để lấy danh sách sản phẩm trong đơn
                    .ThenInclude(ct => ct.MaSanPhamNavigation) // Include cả thông tin sản phẩm
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();

            return View(donHang);
        }
        // ========================================================
        // 11. QUẢN LÝ BÌNH LUẬN & PHẢN HỒI
        // ========================================================
        public async Task<IActionResult> BinhLuan()
        {
                var comments = await _context.BinhLuans
                .Include(b => b.MaSanPhamNavigation)
                .Include(b => b.MaNguoiDungNavigation)
                .OrderByDescending(b => b.NgayGui)
                .ToListAsync();
                
            // Vì file view hiện đã nằm trong Views/Admin/BinhLuan.cshtml 
            // (hoặc Index.cshtml), hệ thống sẽ tự tìm thấy.
            return View(comments); 
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraLoiBinhLuan(int maBinhLuan, string traLoi, bool trangThai) 
        {
        var bl = await _context.BinhLuans.FindAsync(maBinhLuan);
            if (bl != null)
            {
                bl.TraLoi = traLoi;
                bl.TrangThai = trangThai; 

                // --- TẠO THÔNG BÁO CHO NGƯỜI DÙNG ---
                var thongBao = new ThongBao
                {
                    MaNguoiDung = bl.MaNguoiDung,
                    NoiDung = "Admin đã phản hồi bình luận của bạn về sản phẩm.",
                    NgayTao = DateTime.Now,
                    IsRead = false
                };

                // DÙNG LỆNH NÀY THAY VÌ _context.ThongBaos.Add(...)
                _context.Set<ThongBao>().Add(thongBao); 
                // ------------------------------------

                await _context.SaveChangesAsync();
                var count = await _context.Set<ThongBao>().CountAsync(t => t.MaNguoiDung == bl.MaNguoiDung);
                Console.WriteLine("DEBUG: Tong so thong bao cua user " + bl.MaNguoiDung + " la: " + count);
                TempData["Success"] = "Đã phản hồi và gửi thông báo thành công!";
            }
            return RedirectToAction(nameof(BinhLuan));
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaBinhLuan(int id)
        {
            var bl = await _context.BinhLuans.FindAsync(id);
            if (bl != null)
            {
                _context.BinhLuans.Remove(bl);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa bình luận!";
            }
            return RedirectToAction(nameof(BinhLuan));
        }
        // 1. GET: Hiển thị trang trả lời
        [HttpGet] // Đây là hàm để mở trang lên
        [HttpGet]
        public async Task<IActionResult> TraLoi(int id)
        {
            var bl = await _context.BinhLuans
                .Include(b => b.MaSanPhamNavigation)
                .Include(b => b.MaNguoiDungNavigation)
                .FirstOrDefaultAsync(b => b.MaBinhLuan == id);

            if (bl == null) return NotFound();

            // Brother sửa dòng này, thêm "~/Views/BinhLuan/TraLoi.cshtml" vào:
            return View("~/Views/BinhLuan/TraLoi.cshtml", bl); 
        }
    }
}