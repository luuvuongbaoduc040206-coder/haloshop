using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Controllers
{
    public class DonHangController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        public DonHangController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // 1. Trang nhập thông tin thanh toán (CheckOut)
        public IActionResult CheckOut()
        {
            var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            
            // CHẶN CỬA: Nếu chưa đăng nhập, lưu lại URL và đá về trang Đăng nhập
            if (string.IsNullOrEmpty(maNDStr) || !int.TryParse(maNDStr, out int maND)) 
            {
                // Thông báo cụ thể cho người dùng
                TempData["Error"] = "Brother hãy đăng nhập để thực hiện đặt hàng!";
                TempData["ReturnUrl"] = Url.Action("CheckOut", "DonHang"); 
                return RedirectToAction("DangNhap", "NguoiDung");
            }

            var sessionCart = HttpContext.Session.GetString("GioHang");
            var gioHang = string.IsNullOrEmpty(sessionCart) 
                ? new List<CartItem>() 
                : JsonConvert.DeserializeObject<List<CartItem>>(sessionCart);

            if (gioHang == null || !gioHang.Any())
            {
                return RedirectToAction("Index", "GioHang");
            }
            return View(gioHang);
        }

        // 2. Xử lý đặt hàng (Post)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanDatHang(string hoTen, string sdt, string diaChi, string ghiChu, string hinhThucTT)
        {
            var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            
            if (string.IsNullOrEmpty(maNDStr) || !int.TryParse(maNDStr, out int maND)) 
            {
                TempData["Error"] = "Phiên làm việc hết hạn, vui lòng đăng nhập lại.";
                return RedirectToAction("DangNhap", "NguoiDung");
            }

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(diaChi))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ Họ tên, Số điện thoại và Địa chỉ!";
                return RedirectToAction(nameof(CheckOut));
            }

            var sessionCart = HttpContext.Session.GetString("GioHang");
            var gioHang = !string.IsNullOrEmpty(sessionCart) 
                ? JsonConvert.DeserializeObject<List<CartItem>>(sessionCart) 
                : new List<CartItem>();

            if (gioHang == null || !gioHang.Any()) 
            {
                return RedirectToAction("Index", "GioHang");
            }

            try
            {
                var donHang = new DonHang
                {
                    MaNguoiDung = maND,
                    NgayDat = DateTime.Now,
                    TrangThai = "Mới đặt",
                    HoTenNguoiNhan = hoTen,
                    SdtnguoiNhan = sdt,
                    DiaChiGiaoHang = diaChi,
                    GhiChu = ghiChu,
                    HinhThucThanhToan = hinhThucTT ?? "Tiền mặt",
                    TongTien = gioHang.Sum(x => x.ThanhTien)
                };

                _context.DonHangs.Add(donHang);
                await _context.SaveChangesAsync();

                foreach (var item in gioHang)
                {
                    _context.ChiTietDonHangs.Add(new ChiTietDonHang
                    {
                        MaDonHang = donHang.MaDonHang,
                        MaSanPham = item.MaSanPham,
                        SoLuong = item.SoLuong,
                        DonGia = item.Gia
                    });
                }
                await _context.SaveChangesAsync();

                HttpContext.Session.Remove("GioHang");

                if (hinhThucTT == "Chuyển khoản QR")
                {
                    return RedirectToAction("ThanhToanQR", new { id = donHang.MaDonHang });
                }
                
                TempData["Success"] = "Đặt hàng thành công!";
                return RedirectToAction("DatHangThanhCong", new { id = donHang.MaDonHang });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Đã có lỗi xảy ra: " + ex.Message;
                return RedirectToAction(nameof(CheckOut));
            }
        }

        // 3. Hàm Hủy Đơn Hàng
        [HttpPost]
        public async Task<IActionResult> HuyDonHang(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang != null)
            {
                donHang.TrangThai = "Đã hủy";
                _context.DonHangs.Update(donHang);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã hủy đơn hàng thành công!";
            }
            else
            {
                TempData["Error"] = "Không tìm thấy đơn hàng!";
            }
            return RedirectToAction("LichSuDonHang", "NguoiDung");
        }

        // 4. Trang thông báo đặt hàng thành công
        public async Task<IActionResult> DatHangThanhCong(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefaultAsync(m => m.MaDonHang == id);

            if (donHang == null) return NotFound();
            return View(donHang);
        }

        // 5. Trang hiển thị mã QR thanh toán
        public async Task<IActionResult> ThanhToanQR(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();
            return View(donHang);
        }
    }
}