using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;
using System.Diagnostics;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Controllers;

public class HomeController : Controller
{
    private readonly QuanLyHaloGameContext _context;

    public HomeController(QuanLyHaloGameContext context)
    {
        _context = context;
    }

    // Trang chủ: Hiển thị 8 sản phẩm mới nhất
    public async Task<IActionResult> Index()
    {
        var sanPhams = await _context.SanPhams
                                     .OrderByDescending(x => x.MaSanPham)
                                     .Take(8) 
                                     .ToListAsync(); 
        return View(sanPhams);
    }

    // --- PHẦN GIỚI THIỆU (ABOUT) ---
    public IActionResult About()
    {
        return View();
    }

    // --- PHẦN LIÊN HỆ (CONTACT) ---
    // Hiển thị trang liên hệ
    public IActionResult Contact()
    {
        return View();
    }

    // Xử lý gửi tin nhắn từ trang liên hệ
    [HttpPost]
    [ValidateAntiForgeryToken] 
    public IActionResult SendContact(string name, string email, string message)
    {
        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(message))
        {
            // Tại đây brother có thể thêm code lưu vào database hoặc gửi Email nếu cần
            TempData["Success"] = "Cảm ơn brother đã liên hệ! Tin nhắn đã được gửi đến hệ thống Halo Shop.";
        }
        else
        {
            TempData["Error"] = "Vui lòng điền đầy đủ thông tin để Admin hỗ trợ brother nhé!";
        }

        return RedirectToAction("Contact");
    }

    // Xử lý lỗi hệ thống
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}