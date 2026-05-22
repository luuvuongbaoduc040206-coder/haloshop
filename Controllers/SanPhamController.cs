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

    public class SanPhamController : Controller

    {

        private readonly QuanLyHaloGameContext _context;



        public SanPhamController(QuanLyHaloGameContext context)

        {

            _context = context;

        }



        // GET: SanPham

        public async Task<IActionResult> Index(string maLoai)

        {

            var query = _context.SanPhams.Include(s => s.MaLoaiNavigation).AsQueryable();



            if (!string.IsNullOrEmpty(maLoai))

            {

                maLoai = maLoai.Trim();

                query = query.Where(s => s.MaLoaiNavigation != null &&

                                         s.MaLoaiNavigation.MaLoai.ToString() == maLoai);



                var loai = await _context.LoaiHangs

                    .FirstOrDefaultAsync(l => l.MaLoai.ToString() == maLoai);

               

                ViewBag.TenLoai = loai?.TenLoai ?? "Danh mục: " + maLoai;

            }

            else

            {

                ViewBag.TenLoai = "Tất cả sản phẩm";

            }



            return View(await query.ToListAsync());

        }



        // GET: SanPham/Search

        public async Task<IActionResult> Search(string q)

        {

            var query = _context.SanPhams.Include(s => s.MaLoaiNavigation).AsQueryable();



            if (!string.IsNullOrEmpty(q))

            {

                q = q.ToLower().Trim();

                query = query.Where(s => (s.TenSanPham != null && s.TenSanPham.ToLower().Contains(q))

                                      || (s.NhaSanXuat != null && s.NhaSanXuat.ToLower().Contains(q)));

               

                ViewBag.TenLoai = "Kết quả tìm kiếm cho: " + q;

            }



            return View("Index", await query.ToListAsync());

        }



        // GET: SanPham/Details/5

public async Task<IActionResult> Details(int? id)
{
    if (id == null) return NotFound();

    var sanPham = await _context.SanPhams
        .Include(s => s.MaLoaiNavigation)
        .Include(s => s.BinhLuans)
            .ThenInclude(b => b.MaNguoiDungNavigation)
        .FirstOrDefaultAsync(m => m.MaSanPham == id);

    if (sanPham == null) return NotFound();

    // --- TÍNH ĐÁNH GIÁ TRUNG BÌNH ---
    var binhLuanHopLe = sanPham.BinhLuans?.Where(b => b.TrangThai == true).ToList();
    double avgSao = 0;
    if (binhLuanHopLe != null && binhLuanHopLe.Any())
    {
        avgSao = binhLuanHopLe.Average(b => b.SoSao ?? 0);
    }

    // Truyền dữ liệu sang View bằng ViewBag
    ViewBag.AvgSao = Math.Round(avgSao, 1); 
    ViewBag.TongBinhLuan = binhLuanHopLe?.Count ?? 0;

    // ... (Phần logic relatedProducts cũ của Brother vẫn giữ nguyên) ...

    return View("Details", sanPham);
}

        // --- CÁC HÀM ADMIN ---

       

        [AdminAuthorize]

        public IActionResult Create()

        {

            ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai");

            return View();

        }



        [HttpPost]

        [ValidateAntiForgeryToken]

        [AdminAuthorize]

        public async Task<IActionResult> Create([Bind("MaSanPham,TenSanPham,Gia,GiaGiam,SoLuongTon,HinhAnh,MoTaShort,MoTaFull,HeMay,TheLoai,NhaSanXuat,TinhTrang,MaLoai,NgayTao")] SanPham sanPham)

        {

            if (ModelState.IsValid)

            {

                _context.Add(sanPham);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));

            }

            ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", sanPham.MaLoai);

            return View(sanPham);

        }



        [HttpPost]

[ValidateAntiForgeryToken]

[AdminAuthorize]

public async Task<IActionResult> Edit(int id, SanPham sanPham, IFormFile uploadHinh)

{

    if (id != sanPham.MaSanPham) return NotFound();



    // 1. Lấy sản phẩm từ DB

    var sanPhamCu = await _context.SanPhams.FindAsync(id);

    if (sanPhamCu == null) return NotFound();



    // --- BỎ CÁI IF (ModelState.IsValid) Ở ĐÂY ---

    try

    {

        // 2. Gán giá trị mới

        // 2. Gán giá trị mới

        sanPhamCu.TenSanPham = sanPham.TenSanPham;

        sanPhamCu.Gia = sanPham.Gia;

        sanPhamCu.GiaGiam = sanPham.GiaGiam;

        sanPhamCu.SoLuongTon = sanPham.SoLuongTon;

        sanPhamCu.MoTaShort = sanPham.MoTaShort;

        sanPhamCu.MoTaFull = sanPham.MoTaFull;

        sanPhamCu.HeMay = sanPham.HeMay;

        sanPhamCu.TheLoai = sanPham.TheLoai;

        sanPhamCu.NhaSanXuat = sanPham.NhaSanXuat;

        sanPhamCu.MaLoai = sanPham.MaLoai;

        sanPhamCu.TinhTrang = sanPham.TinhTrang; // Thêm nếu cần

        // ... các dòng khác giữ nguyên ...



        // 3. Xử lý ảnh (giữ nguyên code cũ của Brother)

        if (uploadHinh != null && uploadHinh.Length > 0)

        {

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(uploadHinh.FileName);

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

           

            using (var stream = new FileStream(filePath, FileMode.Create))

            {

                await uploadHinh.CopyToAsync(stream);

            }

            sanPhamCu.HinhAnh = fileName; // Cập nhật tên ảnh mới vào sản phẩm

        }



        // 4. Lưu

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));

    }

    catch (Exception ex)

    {

        // Ở đây nè, Brother thay dòng cũ bằng dòng này để thấy lỗi thật sự trên web:

        ModelState.AddModelError("", "Lỗi thật sự là: " + ex.Message);

    }

   

    // Nếu lỗi, vẫn trả về View

    ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", sanPham.MaLoai);

    return View(sanPham);

}

        [AdminAuthorize]

        public async Task<IActionResult> Delete(int? id)

        {

            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams

                .Include(s => s.MaLoaiNavigation)

                .FirstOrDefaultAsync(m => m.MaSanPham == id);

           

            if (sanPham == null) return NotFound();

            return View(sanPham);

        }



        [HttpPost, ActionName("Delete")]

        [ValidateAntiForgeryToken]

        [AdminAuthorize]

        public async Task<IActionResult> DeleteConfirmed(int id)

        {

            var sanPham = await _context.SanPhams.FindAsync(id);

            if (sanPham != null) {

                _context.SanPhams.Remove(sanPham);

                await _context.SaveChangesAsync();

            }

            return RedirectToAction(nameof(Index));

        }



        private bool SanPhamExists(int id) => _context.SanPhams.Any(e => e.MaSanPham == id);

    }

}