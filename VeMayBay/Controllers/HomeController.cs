using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;
namespace VeMayBay.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DiemDen()
        {
            return View();
        }

        public ActionResult TrangChu()
        {
            List<CHUYENBAY> lstCB = db.CHUYENBAYs.Select(t => t).ToList<CHUYENBAY>();
            return View(lstCB);
        }
        
        

       public ActionResult DangKy()
        {
            return View();
        }

        public ActionResult DangXuat()
       {
           Session.Clear();
           return RedirectToAction("TrangChu", "Home");
       }

       [HttpPost]
       //public ActionResult DangKy(USER model)
       //{
       //    if (ModelState.IsValid)
       //    {
       //        // Kiểm tra xem email hoặc CCCD đã tồn tại trong hệ thống chưa
       //        var existingUser = db.USERs.FirstOrDefault(u => u.EMAIL == model.EMAIL || u.CCCD == model.CCCD);
       //        if (existingUser != null)
       //        {
       //            // Nếu người dùng đã tồn tại
       //            ModelState.AddModelError("", "Email hoặc CCCD đã được sử dụng.");
       //            return View(model);
       //        }

       //        // Lưu thông tin người dùng mới vào database
       //        db.USERs.InsertOnSubmit(model);
       //        db.SubmitChanges();

       //        // Điều hướng đến trang đăng nhập sau khi đăng ký thành công
       //        return RedirectToAction("DangNhap");
       //    }
       //    // Nếu có lỗi, trả lại view đăng ký với thông tin người dùng đã nhập
       //    return View(model);
       //}


       
       public ActionResult XemChiTiet(string id)
       {
           CHUYENBAY cb = db.CHUYENBAYs.Where(t => t.MACB == id).FirstOrDefault();

           if (cb == null)
           {
               return HttpNotFound();
           }
           cb.SanBayDi = db.SANBAYs.FirstOrDefault(sb => sb.ID_SB == cb.ID_SB_DEN);
           cb.SanBayDen = db.SANBAYs.FirstOrDefault(sb => sb.ID_SB == cb.ID_SB_DEN);

           return View(cb);
       }


       public ActionResult DangNhap()
       {
           return View();
       }
       //[HttpPost]
       //public ActionResult DangNhap(string Email, string Password)
       //{
       //    // Tìm kiếm người dùng trong database với email và mật khẩu đã nhập
       //    var user = db.USERs.FirstOrDefault(u => u.EMAIL == Email && u.MATKHAU == Password);

       //    if (user != null)
       //    {
       //        // Nếu tìm thấy người dùng, lưu thông tin vào session
       //        Session["UserId"] = user.MA_USER;
       //        Session["UserName"] = user.HOTEN;
       //        Session["UserRole"] = user.ROLE;

       //        // Điều hướng đến trang chủ hoặc trang quản trị dựa trên vai trò
       //        if (user.ROLE == "ADMIN")
       //        {
       //            return RedirectToAction("QuanLy", "Admin");
       //        }
       //        else
       //        {
       //            return RedirectToAction("TrangChu", "Home");
       //        }
       //    }
       //    else
       //    {
       //        // Nếu không tìm thấy, thông báo lỗi
       //        ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
       //        return View();
       //    }
       //}

       public ActionResult Logout()
       {

           Session.Clear();
           return RedirectToAction("TrangChu", "Home");
       }

    }
}
