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
    public class LienHeController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        public LienHeController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // GET: LienHe
        public async Task<IActionResult> Index()
        {
            return View(await _context.LienHes.ToListAsync());
        }

        // GET: LienHe/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lienHe = await _context.LienHes
                .FirstOrDefaultAsync(m => m.MaLienHe == id);
            if (lienHe == null)
            {
                return NotFound();
            }

            return View(lienHe);
        }

        // GET: LienHe/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LienHe/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
       // POST: LienHe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLienHe,HoTen,Email,TieuDe,NoiDung")] LienHe lienHe) // Bỏ bớt các trường không cần khách nhập
        {
            if (ModelState.IsValid)
            {
                lienHe.NgayGui = DateTime.Now; // Tự động thêm ngày gửi
                lienHe.DaTraLoi = false;       // Tự động để là chưa trả lời
                
                _context.Add(lienHe);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Tin nhắn của bạn đã được gửi thành công!";
                return RedirectToAction("Index", "Home"); // Quay về trang chủ hoặc trang Liên hệ
            }
            return View(lienHe);
        }
        // GET: LienHe/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lienHe = await _context.LienHes.FindAsync(id);
            if (lienHe == null)
            {
                return NotFound();
            }
            return View(lienHe);
        }

        // POST: LienHe/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaLienHe,HoTen,Email,TieuDe,NoiDung,NgayGui,DaTraLoi")] LienHe lienHe)
        {
            if (id != lienHe.MaLienHe)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lienHe);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LienHeExists(lienHe.MaLienHe))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(lienHe);
        }

        // GET: LienHe/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lienHe = await _context.LienHes
                .FirstOrDefaultAsync(m => m.MaLienHe == id);
            if (lienHe == null)
            {
                return NotFound();
            }

            return View(lienHe);
        }

        // POST: LienHe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lienHe = await _context.LienHes.FindAsync(id);
            if (lienHe != null)
            {
                _context.LienHes.Remove(lienHe);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LienHeExists(int id)
        {
            return _context.LienHes.Any(e => e.MaLienHe == id);
        }
    }
}
