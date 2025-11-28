using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;
namespace VeMayBay.Controllers
{
    public class DangNhapController : Controller
    {
        //
        // GET: /DangNhap/

        public ActionResult Index()
        {
            return View();
        }
        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");

        [HttpPost]
        public ActionResult DangNhap(DangNhap dn)
        {

            if(dn.tenDN == "Admin" && dn.matKhau == "123456")
            {
                return RedirectToAction("LoadChuyenBay", "Admin");
            } 
            if (ModelState.IsValid)
            {
                //TaiKhoan kh = db.TAIKHOANs.Where(t => t.TENDN == dn.tenDN && t.MATKHAU == dn.matKhau).FirstOrDefault();

                TAIKHOAN tk = db.TAIKHOANs.Where(t => t.TENDN == dn.tenDN && t.MATKHAU == dn.matKhau).FirstOrDefault();

                if (tk != null)
                {
                    Session["User"] = dn.TenDN;
                    Session["MaTK"] = tk.MATK;
                    return RedirectToAction("TrangChu", "Home");
                }

            }
            return View();
        }

     
        public ActionResult DangNhap()
        {
            
            return View();
        }

    }
}
