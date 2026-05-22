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
    [AdminAuthorize] // Chặn khách "vào lén", chỉ Admin mới được vào trang này
    public class LoaiHangController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        public LoaiHangController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. DANH SÁCH LOẠI HÀNG
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var quanLyHaloGameContext = _context.LoaiHangs.Include(l => l.MaLoaiChaNavigation);
            return View(await quanLyHaloGameContext.ToListAsync());
        }

        // ==========================================
        // 2. CHI TIẾT LOẠI HÀNG
        // ==========================================
        public async Task<IActionResult> Create()
        {
            // Hiển thị tên loại cha thay vì chỉ hiển thị mã số cho dễ nhìn
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLoai,TenLoai,MaLoaiCha")] LoaiHang loaiHang)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loaiHang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", loaiHang.MaLoaiCha);
            return View(loaiHang);
        }

        // ==========================================
        // 3. CHỈNH SỬA LOẠI HÀNG
        // ==========================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var loaiHang = await _context.LoaiHangs.FindAsync(id);
            if (loaiHang == null) return NotFound();
            
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", loaiHang.MaLoaiCha);
            return View(loaiHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaLoai,TenLoai,MaLoaiCha")] LoaiHang loaiHang)
        {
            if (id != loaiHang.MaLoai) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiHang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiHangExists(loaiHang.MaLoai)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", loaiHang.MaLoaiCha);
            return View(loaiHang);
        }

        // ==========================================
        // 4. XÓA LOẠI HÀNG
        // ==========================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var loaiHang = await _context.LoaiHangs
                .Include(l => l.MaLoaiChaNavigation)
                .FirstOrDefaultAsync(m => m.MaLoai == id);
            
            if (loaiHang == null) return NotFound();

            return View(loaiHang);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loaiHang = await _context.LoaiHangs.FindAsync(id);
            if (loaiHang != null)
            {
                _context.LoaiHangs.Remove(loaiHang);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: LoaiHang/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var loaiHang = await _context.LoaiHangs
                .Include(l => l.MaLoaiChaNavigation)
                .FirstOrDefaultAsync(m => m.MaLoai == id);
            if (loaiHang == null) return NotFound();

            return View(loaiHang);
        }

        private bool LoaiHangExists(int id)
        {
            return _context.LoaiHangs.Any(e => e.MaLoai == id);
        }
    }
}