using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Controllers
{
    public class BinhLuanController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        // Danh sách từ khóa nhạy cảm - Brother có thể thêm tùy ý
        private readonly string[] _badWords = { "dm", "vcl", "vãi", "đậu xanh", "chết" };

        public BinhLuanController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // ==========================================
        // DÀNH CHO KHÁCH HÀNG (PUBLIC)
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiBinhLuan(int MaSanPham, string NoiDung, int SoSao)
        {
            if (string.IsNullOrEmpty(NoiDung))
            {
                return RedirectToAction("Details", "SanPham", new { id = MaSanPham });
            }

            // 1. Logic lọc từ khóa nhạy cảm (Giữ nguyên của Brother)
            string filteredContent = NoiDung;
            foreach (var word in _badWords)
            {
                if (filteredContent.Contains(word, StringComparison.OrdinalIgnoreCase))
                {
                    filteredContent = System.Text.RegularExpressions.Regex.Replace(
                        filteredContent, word, "***", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                }
            }

            // --- BẮT ĐẦU SỬA Ở ĐÂY ---
            // Lấy ID người dùng từ Session (Giả sử lúc đăng nhập Brother lưu bằng key "MaNguoiDung")
            // Nếu Brother lưu bằng key khác thì thay tên key vào nhé
            string? maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            int? userId = null;

            // 2. Chuyển đổi an toàn từ chuỗi sang số (int)
            if (!string.IsNullOrEmpty(maNDStr) && int.TryParse(maNDStr, out int parsedId))
            {
                userId = parsedId;
            }

            // 3. Tạo đối tượng và gán userId
            var binhLuan = new BinhLuan
            {
                MaSanPham = MaSanPham,
                NoiDung = filteredContent,
                SoSao = SoSao,
                NgayGui = DateTime.Now,
                TrangThai = true,
                LoaiBinhLuan = SoSao > 0 ? "Đánh giá" : "Hỏi đáp",
                
                // Gán userId đã chuyển đổi vào đây
                MaNguoiDung = userId 
            };
            // --- KẾT THÚC SỬA ---

            _context.BinhLuans.Add(binhLuan);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "SanPham", new { id = MaSanPham });
        }


        // ==========================================
        // DÀNH CHO ADMIN (QUẢN TRỊ)
        // ==========================================

        [AdminAuthorize]
        public async Task<IActionResult> Index()
        {
            var quanLyHaloGameContext = _context.BinhLuans
                .Include(b => b.MaNguoiDungNavigation)
                .Include(b => b.MaSanPhamNavigation);
            return View(await quanLyHaloGameContext.ToListAsync());
        }

        [AdminAuthorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var binhLuan = await _context.BinhLuans
                .Include(b => b.MaNguoiDungNavigation)
                .Include(b => b.MaSanPhamNavigation)
                .FirstOrDefaultAsync(m => m.MaBinhLuan == id);

            if (binhLuan == null) return NotFound();

            return View(binhLuan);
        }
        [AdminAuthorize]
        public IActionResult Create()
        {
            ViewData["MaNguoiDung"] = new SelectList(_context.NguoiDungs, "MaNguoiDung", "TenDangNhap");
            ViewData["MaSanPham"] = new SelectList(_context.SanPhams, "MaSanPham", "TenSanPham");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public async Task<IActionResult> Create([Bind("MaBinhLuan,NoiDung,NgayGui,LoaiBinhLuan,SoSao,TrangThai,MaSanPham,MaNguoiDung")] BinhLuan binhLuan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(binhLuan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaNguoiDung"] = new SelectList(_context.NguoiDungs, "MaNguoiDung", "TenDangNhap", binhLuan.MaNguoiDung);
            ViewData["MaSanPham"] = new SelectList(_context.SanPhams, "MaSanPham", "TenSanPham", binhLuan.MaSanPham);
            return View(binhLuan);
        }

        [AdminAuthorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var binhLuan = await _context.BinhLuans
            .Include(b => b.MaNguoiDungNavigation)
            .Include(b => b.MaSanPhamNavigation)
            .FirstOrDefaultAsync(m => m.MaBinhLuan == id);
            if (binhLuan == null) return NotFound();

            ViewData["MaNguoiDung"] = new SelectList(_context.NguoiDungs, "MaNguoiDung", "TenDangNhap", binhLuan.MaNguoiDung);
            ViewData["MaSanPham"] = new SelectList(_context.SanPhams, "MaSanPham", "TenSanPham", binhLuan.MaSanPham);
            return View(binhLuan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public async Task<IActionResult> Edit(int id, [Bind("MaBinhLuan,NoiDung,NgayGui,LoaiBinhLuan,SoSao,TrangThai,MaSanPham,MaNguoiDung,TraLoi")] BinhLuan binhLuan)
        {
            if (id != binhLuan.MaBinhLuan) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(binhLuan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BinhLuanExists(binhLuan.MaBinhLuan)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaNguoiDung"] = new SelectList(_context.NguoiDungs, "MaNguoiDung", "TenDangNhap", binhLuan.MaNguoiDung);
            ViewData["MaSanPham"] = new SelectList(_context.SanPhams, "MaSanPham", "TenSanPham", binhLuan.MaSanPham);
            return View(binhLuan);
        }

        [AdminAuthorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var binhLuan = await _context.BinhLuans
                .Include(b => b.MaNguoiDungNavigation)
                .Include(b => b.MaSanPhamNavigation)
                .FirstOrDefaultAsync(m => m.MaBinhLuan == id);

            if (binhLuan == null) return NotFound();

            return View(binhLuan);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AdminAuthorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var binhLuan = await _context.BinhLuans.FindAsync(id);
            if (binhLuan != null)
            {
                _context.BinhLuans.Remove(binhLuan);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BinhLuanExists(int id)
        {
            return _context.BinhLuans.Any(e => e.MaBinhLuan == id);
        }
        
    }
}