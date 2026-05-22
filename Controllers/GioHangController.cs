using Microsoft.AspNetCore.Mvc;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Controllers
{
    public class GioHangController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        public GioHangController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // ========================================================
        // THUẬT THỨC HỖ TRỢ: LẤY GIỎ HÀNG TỪ SESSION
        // ========================================================
        private List<CartItem> GetCartItems()
        {
            return HttpContext.Session.Get<List<CartItem>>("GioHang") ?? new List<CartItem>();
        }

        // ========================================================
        // 1. XEM CHI TIẾT GIỎ HÀNG
        // ========================================================
        public IActionResult Index()
        {
            var myCart = GetCartItems();
            return View(myCart);
        }

        // ========================================================
        // 2. THÊM SẢN PHẨM VÀO GIỎ HÀNG (Có kiểm tra đăng nhập)
        // ========================================================
            public async Task<IActionResult> AddToCart(int id)
            {
                // Kiểm tra kỹ hơn: Kiểm tra ID người dùng
                var userId = HttpContext.Session.GetString("MaNguoiDung"); // Sửa ở đây luôn
                if (string.IsNullOrEmpty(userId))
                {
                    TempData["LoginRequired"] = "Brother vui lòng đăng nhập trước khi mua hàng!";
                    return RedirectToAction("DangNhap", "NguoiDung");
                }
            var myCart = GetCartItems();
            var item = myCart.SingleOrDefault(p => p.MaSanPham == id);

            if (item == null)
            {
                var sp = await _context.SanPhams.SingleOrDefaultAsync(p => p.MaSanPham == id);
                if (sp != null)
                {
                    item = new CartItem
                    {
                        MaSanPham = id,
                        TenSanPham = sp.TenSanPham ?? "Không tên",
                        Gia = sp.Gia, 
                        SoLuong = 1,
                        HinhAnh = sp.HinhAnh
                    };
                    myCart.Add(item);
                    TempData["Success"] = $"🎮 Tuyệt vời! {item.TenSanPham} đã được thêm vào giỏ hàng.";
                }
                else
                {
                    TempData["Error"] = "Sản phẩm không tồn tại!";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                item.SoLuong++;
                TempData["Success"] = $"➕ Đã tăng số lượng {item.TenSanPham}!";
            }

            HttpContext.Session.Set("GioHang", myCart);
            return RedirectToAction(nameof(Index)); // Chuyển thẳng tới trang giỏ hàng để khách check
        }
        // ========================================================
// 2b. THÊM GIỎ HÀNG QUA AJAX (Dành cho thông báo SweetAlert2)
// ========================================================
[HttpPost]
public async Task<IActionResult> ThemGioHang(int id)
{
    
    // 1. Kiểm tra đăng nhập y như hàm cũ của Brother
    var userId = HttpContext.Session.GetString("MaNguoiDung"); 
    
    if (string.IsNullOrEmpty(userId)) // Kiểm tra chuỗi rỗng thay vì check null của số
    {
        return Json(new { success = false, message = "Brother vui lòng đăng nhập đã nhé!" });
    }

    var myCart = GetCartItems();
    var item = myCart.SingleOrDefault(p => p.MaSanPham == id);

    if (item == null)
    {
        var sp = await _context.SanPhams.SingleOrDefaultAsync(p => p.MaSanPham == id);
        if (sp != null)
        {
            item = new CartItem
            {
                MaSanPham = id,
                TenSanPham = sp.TenSanPham ?? "Không tên",
                Gia = sp.Gia,
                SoLuong = 1,
                HinhAnh = sp.HinhAnh
            };
            myCart.Add(item);
        }
        else
        {
            return Json(new { success = false, message = "Sản phẩm này không tồn tại rồi Brother ơi!" });
        }
    }
    else
    {
        item.SoLuong++;
    }

    // Lưu lại Session
    HttpContext.Session.Set("GioHang", myCart);

    // Trả về JSON cho Ajax ở Layout nhận diện
    return Json(new { 
        success = true, 
        tongSoLuong = myCart.Sum(x => x.SoLuong) 
    });
}
        // ========================================================
        // 3. CẬP NHẬT SỐ LƯỢNG (UPDATE)
        // ========================================================
        [HttpPost]
        public IActionResult UpdateCart(int id, int soLuongMoi)
        {
            var myCart = GetCartItems();
            var item = myCart.SingleOrDefault(p => p.MaSanPham == id);

            if (item != null)
            {
                if (soLuongMoi > 0)
                {
                    item.SoLuong = soLuongMoi;
                    TempData["Success"] = "🚀 Đã cập nhật số lượng mới cho sản phẩm!";
                }
                else 
                {
                    myCart.Remove(item);
                    TempData["Success"] = "🗑️ Đã xóa sản phẩm khỏi giỏ hàng.";
                }
            }

            HttpContext.Session.Set("GioHang", myCart);
            return RedirectToAction(nameof(Index));
        }

        // ========================================================
        // 4. XÓA MỘT SẢN PHẨM (DELETE)
        // ========================================================
        public IActionResult RemoveCart(int id)
        {
            var myCart = GetCartItems();
            var item = myCart.SingleOrDefault(p => p.MaSanPham == id);
            
            if (item != null) 
            {
                myCart.Remove(item);
                TempData["Success"] = $"🗑️ Đã bỏ {item.TenSanPham} ra khỏi giỏ hàng.";
            }

            HttpContext.Session.Set("GioHang", myCart);
            
            var urlQuayLai = Request.Headers["Referer"].ToString();
            return !string.IsNullOrEmpty(urlQuayLai) ? Redirect(urlQuayLai) : RedirectToAction(nameof(Index));
        }

        // ========================================================
        // 5. XÓA SẠCH GIỎ HÀNG (CLEAR ALL)
        // ========================================================
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("GioHang");
            TempData["Success"] = "🧹 Giỏ hàng đã được dọn dẹp sạch sẽ!";
            return RedirectToAction(nameof(Index));
        }
    }
}