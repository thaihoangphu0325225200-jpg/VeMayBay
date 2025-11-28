using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;

namespace VeMayBay.Controllers
{
    public class NguoiDungController : Controller
    {
        //
        // GET: /NguoiDung/

        public ActionResult Index()
        {
            return View();
        }
        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");
        
        public ActionResult QuanLyVe()
        {

            List<DONDATVE> dv = db.DONDATVEs.Where(t => t.MATK == (int)Session["MaTK"]).ToList<DONDATVE>();
                
            return View(dv);
        }

        public ActionResult HuyDon(string id)
        {
            var don = db.DONDATVEs.Where(t => t.MADON == id).FirstOrDefault();
            if (don != null && don.TINHTRANG == "Đang chờ xử lý")
            {
                don.TINHTRANG = "Đã hủy";
                db.SubmitChanges();
            }
            return RedirectToAction("QuanLyVe");
        }

        public ActionResult XemChiTiet(string id)
        {
            List<CHITIET_VE> ct = db.CHITIET_VEs.Where(t => t.MADON == id).ToList<CHITIET_VE>();
            return View(ct);
        }
    }
}
