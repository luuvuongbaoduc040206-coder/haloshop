using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

public class AdminAuthorize : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // Lấy MaVaiTro từ Session
        var maVaiTro = context.HttpContext.Session.GetInt32("MaVaiTro");

        // Nếu không phải Admin (MaVaiTro != 1) thì đá ra trang Login
        if (maVaiTro != 1)
        {
            context.Result = new RedirectToActionResult("Login", "NguoiDung", null);
        }
        base.OnActionExecuting(context);
    }
}