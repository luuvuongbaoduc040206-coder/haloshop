using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Mail;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Controllers
{
    public class NguoiDungController : Controller
    {
        private readonly QuanLyHaloGameContext _context;

        public NguoiDungController(QuanLyHaloGameContext context)
        {
            _context = context;
        }

        // --- ĐÃ TỐI ƯU HÀM NÀY ĐỂ LAYOUT LUÔN NHẬN DIỆN ĐƯỢC TÊN USER ---
        private void SetUserSession(NguoiDung user)
        {
            HttpContext.Session.SetString("TenDangNhap", user.TenDangNhap ?? "");
            HttpContext.Session.SetString("TenUser", user.TenDangNhap ?? "Người dùng"); 
            HttpContext.Session.SetString("MaNguoiDung", user.MaNguoiDung.ToString()); // Lưu dưới dạng chuỗi
            HttpContext.Session.SetInt32("MaVaiTro", user.MaVaiTro ?? 2);
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
        }

        private async Task SendEmailOTP(string email, string otp, string reason = "xác thực hệ thống")
        {
            try {
                var fromAddress = new MailAddress("luuvuongbaoduc040206@gmail.com", "HaloGame Support");
                var toAddress = new MailAddress(email);
                string fromPassword = "vsjxztitwxcvxfus"; 
                string subject = $"Mã xác thực OTP - {reason}";
                string body = $@"<div style='font-family: Arial; border: 1px solid #ddd; padding: 20px;'>
                                <h2>Xác thực Halo Shop</h2>
                                <p>Mã OTP của bạn là: <b>{otp}</b></p>
                            </div>";
                var smtp = new SmtpClient { Host = "smtp.gmail.com", Port = 587, EnableSsl = true, UseDefaultCredentials = false, Credentials = new NetworkCredential(fromAddress.Address, fromPassword) };
                using (var message = new MailMessage(fromAddress, toAddress) { Subject = subject, Body = body, IsBodyHtml = true })
                {
                    await smtp.SendMailAsync(message);
                }
            } catch { /* Bỏ qua lỗi gửi mail để tránh crash ứng dụng */ }
        }

        [HttpGet]
        public IActionResult DangNhap()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("TenUser")))
            {
                return (HttpContext.Session.GetInt32("MaVaiTro") == 1) ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
public async Task<IActionResult> DangNhap(string TenDangNhap, string MatKhau)
{
    // 1. Xóa sạch các TempData cũ khi bắt đầu một lần Đăng nhập mới
    TempData.Remove("Error");
    TempData.Remove("LoginRequired");
    TempData.Remove("Success");

    if (string.IsNullOrEmpty(TenDangNhap) || string.IsNullOrEmpty(MatKhau))
    {
        TempData["Error"] = "Vui lòng nhập đầy đủ thông tin!";
        return View();
    }

    var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.TenDangNhap == TenDangNhap);
    
    if (user != null)
    {
        bool isPasswordCorrect = false;
        try { isPasswordCorrect = BCrypt.Net.BCrypt.Verify(MatKhau, user.MatKhau); }
        catch { isPasswordCorrect = (user.MatKhau == MatKhau); }

        if (isPasswordCorrect)
        {
            if (user.IsVerified != true && user.TenDangNhap?.ToLower() != "admin")
            {
                TempData["Error"] = "Tài khoản chưa được xác thực OTP!";
                return View();
            }

            SetUserSession(user);
            return (user.MaVaiTro == 1 || user.TenDangNhap?.ToLower() == "admin") 
                    ? RedirectToAction("Index", "Admin") 
                    : RedirectToAction("Index", "Home");
        }
    }

    // Nếu tới đây nghĩa là user null hoặc sai mật khẩu
    TempData["Error"] = "Tên đăng nhập hoặc mật khẩu không chính xác!";
    return View();
}

        // Hàm Logout sau khi đã tối ưu
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Xóa sạch sẽ toàn bộ Session
            // Thêm một thông báo nhỏ để khách biết đã thoát
            TempData["Success"] = "Đã đăng xuất thành công!";
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        // Lỗi 404 - "Trang không tồn tại" khi click Menu
        public async Task<IActionResult> Profile()
        {
            // 1. Kiểm tra xem người dùng đã đăng nhập chưa
            var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            if (string.IsNullOrEmpty(maNDStr) || !int.TryParse(maNDStr, out int maND))
            {
                TempData["LoginRequired"] = "Vui lòng đăng nhập để xem hồ sơ!";
                return RedirectToAction("DangNhap");
            }

            // 2. Tìm thông tin người dùng trong Database
            var user = await _context.NguoiDungs.FindAsync(maND);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }
        // Feature: Cập nhật thông tin cá nhân (Profile Update)
        [HttpPost]
        // Brother nhớ thêm "string ConfirmPassword" vào cuối danh sách này nhé
        public async Task<IActionResult> UpdateProfile(string HoTen, string DiaChi, string Avatar, string NewPassword, string ConfirmPassword)
        {
            var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            if (string.IsNullOrEmpty(maNDStr) || !int.TryParse(maNDStr, out int maND)) return RedirectToAction("DangNhap");

            var user = await _context.NguoiDungs.FindAsync(maND);
            if (user != null)
            {
                // Bây giờ biến ConfirmPassword đã tồn tại, lỗi CS0103 sẽ biến mất
                if (!string.IsNullOrEmpty(NewPassword))
                {
                    if (NewPassword != ConfirmPassword)
                    {
                        TempData["Error"] = "Mật khẩu xác nhận không khớp!";
                        return RedirectToAction("Profile");
                    }
                    user.MatKhau = BCrypt.Net.BCrypt.HashPassword(NewPassword);
                }

                user.HoTen = HoTen;
                user.DiaChi = DiaChi;
                user.Avatar = Avatar;

                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật hồ sơ thành công!";
            }

            return RedirectToAction("Profile");
        }
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(NguoiDung nguoiDung, string ConfirmPassword)
        {
            if (nguoiDung.MatKhau != ConfirmPassword)
            {
                TempData["Error"] = "Mật khẩu xác nhận không trùng khớp!";
                return View(nguoiDung);
            }

            var exists = await _context.NguoiDungs.AnyAsync(u => u.TenDangNhap == nguoiDung.TenDangNhap || u.Email == nguoiDung.Email);
            if (exists)
            {
                TempData["Error"] = "Tên đăng nhập hoặc Email đã tồn tại!";
                return View(nguoiDung);
            }

            nguoiDung.MatKhau = BCrypt.Net.BCrypt.HashPassword(nguoiDung.MatKhau);
            nguoiDung.MaVaiTro = 2; 
            nguoiDung.NgayTao = DateTime.Now;
            nguoiDung.IsVerified = false;
            string otpCode = new Random().Next(100000, 999999).ToString();
            nguoiDung.MaOtp = otpCode;
            nguoiDung.ThoiGianHetHanOtp = DateTime.Now.AddMinutes(5);

            _context.Add(nguoiDung);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(nguoiDung.Email))
            {
                await SendEmailOTP(nguoiDung.Email!, otpCode, "hoàn tất đăng ký");
                return RedirectToAction("VerifyOTP", new { email = nguoiDung.Email });
            }
            return View(nguoiDung);
        }

        public IActionResult VerifyOTP(string email) { ViewBag.Email = email; return View(); }

        [HttpPost]
            public async Task<IActionResult> VerifyOTP(string email, string otp)
            {
                var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email && u.MaOtp == otp);
                if (user != null && user.ThoiGianHetHanOtp > DateTime.Now)
                {
                    user.IsVerified = true; 
                    user.MaOtp = null;
                    _context.Update(user); 
                    await _context.SaveChangesAsync();
                    
                    // --- THÊM DÒNG NÀY ĐỂ BÁO THÀNH CÔNG ---
                    TempData["Success"] = "Đã tạo tài khoản thành công! Brother đăng nhập ngay nhé.";
                    
                    return RedirectToAction("DangNhap");
                }
                TempData["Error"] = "OTP không hợp lệ hoặc hết hạn!";
                ViewBag.Email = email; 
                return View();
            }
        [HttpGet]
public IActionResult ForgotPassword() => View();

[HttpPost]
public async Task<IActionResult> ForgotPassword(string email)
{
    var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email);
    if (user == null) { TempData["Error"] = "Email không tồn tại!"; return View(); }

    string otpCode = new Random().Next(100000, 999999).ToString();
    user.MaOtp = otpCode;
    user.ThoiGianHetHanOtp = DateTime.Now.AddMinutes(5);
    _context.Update(user);
    await _context.SaveChangesAsync();

    await SendEmailOTP(user.Email!, otpCode, "khôi phục mật khẩu");
    return RedirectToAction("ResetPassword", new { email = email });
}

[HttpGet]
public IActionResult ResetPassword(string email) 
{ 
    ViewBag.Email = email; 
    return View(); 
}

[HttpPost]
public async Task<IActionResult> ResetPassword(string email, string otp, string NewPassword, string ConfirmPassword)
{
    // 1. Kiểm tra mật khẩu có trống hay không
    if (string.IsNullOrEmpty(NewPassword)) 
    { 
        TempData["Error"] = "Mật khẩu mới không được để trống!"; 
        ViewBag.Email = email; 
        return View(); 
    }
    // 2. Kiểm tra khớp mật khẩu (Đoạn cũ của Brother)
    if (NewPassword != ConfirmPassword) 
    { 
        TempData["Error"] = "Mật khẩu xác nhận không trùng khớp!"; 
        ViewBag.Email = email; // Để giữ lại email
        return View(); 
    }

    // Kiểm tra user trong DB
    var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == email && u.MaOtp == otp);
    
    if (user != null && user.ThoiGianHetHanOtp > DateTime.Now)
    {
        user.MatKhau = BCrypt.Net.BCrypt.HashPassword(NewPassword);
        user.MaOtp = null; // Xóa OTP sau khi dùng
        _context.Update(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đổi mật khẩu thành công!";
        return RedirectToAction("DangNhap");
    }
    
    ViewBag.Error = "OTP không hợp lệ hoặc hết hạn!";
    ViewBag.Email = email;
    return View();
}

        public async Task<IActionResult> LichSuDonHang()
        {
            var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            if (string.IsNullOrEmpty(maNDStr) || !int.TryParse(maNDStr, out int maND)) return RedirectToAction("DangNhap");
            
            var orders = await _context.DonHangs.Where(dh => dh.MaNguoiDung == maND).OrderByDescending(dh => dh.NgayDat).ToListAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> HuyDonHang(int maDonHang)
        {
            // Kiểm tra session để chắc chắn là chủ đơn hàng đang hủy
            var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
            if (string.IsNullOrEmpty(maNDStr)) return RedirectToAction("DangNhap");

            var donHang = await _context.DonHangs.FindAsync(maDonHang);
            
            // Chỉ cho hủy nếu đúng là của người dùng đó và trạng thái hợp lệ
            if (donHang != null && donHang.MaNguoiDung.ToString() == maNDStr && donHang.TrangThai == "Mới đặt")
            {
                donHang.TrangThai = "Đã hủy";
                _context.Update(donHang); 
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hủy đơn hàng thành công!";
            }
            else
            {
                TempData["Error"] = "Không thể hủy đơn hàng này!";
            }
            return RedirectToAction("LichSuDonHang");
        }
        [HttpGet]
        public IActionResult GetUnreadCount()
        {
            // Lấy ID người dùng từ Session
           var userIdStr = HttpContext.Session.GetString("MaNguoiDung");
            if (string.IsNullOrEmpty(userIdStr)) return Json(new { count = 0 });

            int userId = int.Parse(userIdStr);
            
            // Sử dụng Set<ThongBao>() thay vì .ThongBaos
            int count = _context.Set<LuuVuongBaoDuc_DH24TIN07_BaoCao.Models.ThongBao>()
                                .Count(t => t.MaNguoiDung == userId && t.IsRead == false);
            
            return Json(new { count = count });
        }
        // Thêm hàm này vào NguoiDungController để hiển thị danh sách thông báo
        public async Task<IActionResult> DanhSachThongBao()
        {
           var maNDStr = HttpContext.Session.GetString("MaNguoiDung");
        if (string.IsNullOrEmpty(maNDStr)) return RedirectToAction("DangNhap");
        int userId = int.Parse(maNDStr);

        // Sử dụng Set<ThongBao>() thay vì .ThongBaos
        var list = await _context.Set<LuuVuongBaoDuc_DH24TIN07_BaoCao.Models.ThongBao>()
                    .Where(t => t.MaNguoiDung == userId)
                    .OrderByDescending(t => t.NgayTao)
                    .ToListAsync();

        return View(list);
        }
    }
}