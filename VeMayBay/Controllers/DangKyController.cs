using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;

namespace VeMayBay.Controllers
{
    public class DangKyController : Controller
    {
        //
        // GET: /DangKy/

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DangKy()
        {
            return View();
        }

        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");
        [HttpPost]
        public ActionResult DangKy(TAIKHOAN kh)
        {
            if (ModelState.IsValid)
            {
               if(kh.MATKHAU == kh.XacThucMatKhau)
               {
                   db.TAIKHOANs.InsertOnSubmit(kh);
                   db.SubmitChanges();
                   return RedirectToAction("DangNhap", "DangNhap");
               }
               else
               {
                   TempData["Error"] = "Mật khẩu nhập lại không trùng khớp!.";
               }
                
                

            }
            return View();

        }

    }
}
