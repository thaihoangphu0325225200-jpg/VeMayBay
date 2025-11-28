using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;

namespace VeMayBay.Controllers
{
    public class AdminController : Controller
    {
        //
        // GET: /Admin/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult QuanLy()
        {
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "ADMIN")
            {
                return View();
            }
            else
            {

                return RedirectToAction("TrangChu", "Home");
            }
        }
        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");
        
        public ActionResult Admin()
        {
            return View();
        }

        public ActionResult LoadChuyenBay()
        {
            List<CHUYENBAY> list = db.CHUYENBAYs.Select(t => t).ToList<CHUYENBAY>();
            return View(list);
        }


        //Tìm kiếm chuyến bay
        public ActionResult TimKiemChuyenBay(string searchQuery = "")
        {
            // Lấy dữ liệu chuyến bay từ database
            var danhSachChuyenBay = db.CHUYENBAYs.ToList();

            // Lọc theo tên chuyến bay nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchQuery))
            {
                danhSachChuyenBay = danhSachChuyenBay
                    .Where(cb => cb.TENCB.ToLower().Contains(searchQuery.ToLower()))
                    .ToList();
            }

            // Trả dữ liệu về View
            return View(danhSachChuyenBay);
        }



        //Tìm kiếm chuyến bay
        public ActionResult TimKiemHanhKhach(string searchQuery = "")
        {
            // Lấy dữ liệu chuyến bay từ database
            var danhSachHanhKhach = db.KHACHHANGs.ToList();

            // Lọc theo tên chuyến bay nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchQuery))
            {
                danhSachHanhKhach = danhSachHanhKhach
                    .Where(cb => cb.MAKH.ToLower().Contains(searchQuery.ToLower()))
                    .ToList();
            }

            // Trả dữ liệu về View
            return View(danhSachHanhKhach);
        }




        //Thêm chuyến bay
        public ActionResult CreateChuyenBay()
        {
            CHUYENBAY chuyenBay = new CHUYENBAY();

            // Lấy danh sách sân bay để điền vào dropdown
            var listSBBay = db.SANBAYs.ToList(); // Giả sử bảng sân bay có tên là SANBAY

            // Đưa danh sách sân bay vào ViewBag hoặc ViewData
            ViewBag.SanBayDiList = new SelectList(listSBBay, "ID_SB", "TENSB", chuyenBay.ID_SB_DI);
            ViewBag.SanBayDenList = new SelectList(listSBBay, "ID_SB", "TENSB", chuyenBay.ID_SB_DEN);
            return View();
        }

        [HttpPost]
        public ActionResult Create(CHUYENBAY cb, HttpPostedFileBase AnhBia)
        {
            if(ModelState.IsValid)
            {
                if (AnhBia != null && AnhBia.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(AnhBia.FileName);
                    string path = Path.Combine(Server.MapPath("~\\assets\\img\\" + fileName));
                    AnhBia.SaveAs(path);
                    cb.ANHBIA = fileName;

                }
                db.CHUYENBAYs.InsertOnSubmit(cb);
                try
                {
                    db.SubmitChanges();
                }
                catch(Exception ex)
                {

                }
                
                return RedirectToAction("LoadChuyenBay");
                
            }
            return View(cb);
        }

        public ActionResult DeleteChuyenBay(string id)
        {
           

            // Kiểm tra chuyến bay tồn tại
            var chuyenBay = db.CHUYENBAYs.SingleOrDefault(cb => cb.MACB == id);
            if (chuyenBay == null)
            {
                TempData["Error"] = "Chuyến bay không tồn tại.";
                return RedirectToAction("LoadChuyenBay");
            }

            // Kiểm tra khóa ngoại trong bảng Chi tiết đơn đặt vé
            var isReferenced = db.CHITIET_VEs.Any(ct => ct.MACB == id);
            if (isReferenced)
            {
                TempData["Error"] = "Không thể xóa chuyến bay vì có dữ liệu liên quan trong hệ thống.";
                return RedirectToAction("LoadChuyenBay");
            }

            // Lấy danh sách các bản ghi trong GiaHangVe liên quan đến chuyến bay
            var giaHangVeList = db.GIAHANGVEs.Where(g => g.MACB == id).ToList();
            if (giaHangVeList.Any())
            {
                db.GIAHANGVEs.DeleteAllOnSubmit(giaHangVeList);
            }

            // Thực hiện xóa chuyến bay
            db.CHUYENBAYs.DeleteOnSubmit(chuyenBay);
            db.SubmitChanges();

            TempData["Success"] = "Xóa chuyến bay thành công.";
            return RedirectToAction("LoadChuyenBay");
        }

        public ActionResult Edit_ChuyenBay(string id)
        {
            var chuyenBay = db.CHUYENBAYs.SingleOrDefault(cb => cb.MACB == id);
            if (chuyenBay == null)
            {
                TempData["Error"] = "Chuyến bay không tồn tại.";
                return RedirectToAction("LoadChuyenBay");
            }
            // Lấy danh sách sân bay để điền vào dropdown
            var listSBBay = db.SANBAYs.ToList(); // Giả sử bảng sân bay có tên là SANBAY

            // Đưa danh sách sân bay vào ViewBag hoặc ViewData
            ViewBag.SanBayDiList = new SelectList(listSBBay, "ID_SB", "TENSB", chuyenBay.ID_SB_DI);
            ViewBag.SanBayDenList = new SelectList(listSBBay, "ID_SB", "TENSB", chuyenBay.ID_SB_DEN);


            return View(chuyenBay);
        }

        [HttpPost]
        public ActionResult Edit_ChuyenBay(CHUYENBAY cb, HttpPostedFileBase AnhBia)
        {
            var existingChuyenBay = db.CHUYENBAYs.SingleOrDefault(c => c.MACB == cb.MACB);
            if (existingChuyenBay == null)
            {
                TempData["Error"] = "Chuyến bay không tồn tại.";
                return RedirectToAction("LoadChuyenBay");
            }
            // Cập nhật thông tin chuyến bay
            existingChuyenBay.TENCB = cb.TENCB;
            existingChuyenBay.MAMAYBAY = cb.MAMAYBAY;
            existingChuyenBay.ID_SB_DI = cb.ID_SB_DI;
            existingChuyenBay.ID_SB_DEN = cb.ID_SB_DEN;
            existingChuyenBay.GIO_KHOIHANH = cb.GIO_KHOIHANH;
            existingChuyenBay.GIO_HACANH = cb.GIO_HACANH;
            existingChuyenBay.THOILUONGBAY = cb.THOILUONGBAY;
            existingChuyenBay.NGAYBAY = cb.NGAYBAY;
            existingChuyenBay.GIA_COBAN = cb.GIA_COBAN;
            if(AnhBia != null && AnhBia.ContentLength >0)
            {
                string fileName = Path.GetFileName(AnhBia.FileName);
                string path = Path.Combine(Server.MapPath("~\\assets\\img\\" + fileName));
                AnhBia.SaveAs(path);
                existingChuyenBay.ANHBIA = fileName;
                
            }
            db.SubmitChanges();

            //TempData["Success"] = "Cập nhật chuyến bay thành công.";
            
            return RedirectToAction("LoadChuyenBay");
        }

       
        // Phương thức hiển thị trang cập nhật số lượng ghế
        public ActionResult Edit_SoLuongGhe(string id)
        {
            var chuyenBay = db.CHUYENBAYs.SingleOrDefault(cb => cb.MACB == id);
            if (chuyenBay == null)
            {
                TempData["Error"] = "Chuyến bay không tồn tại.";
                return RedirectToAction("LoadChuyenBay");
            }

            // Lấy danh sách các hạng vé của chuyến bay
            var giaHangVeList = db.GIAHANGVEs.Where(g => g.MACB == id).ToList();
            return View(giaHangVeList);
        }

        // Phương thức cập nhật số lượng ghế
        [HttpPost]
        public ActionResult Update_SoLuongGhe(List<GIAHANGVE> updatedGiaHangVe)
        {
            if (updatedGiaHangVe != null)
            {
                foreach (var item in updatedGiaHangVe)
                {
                    var giaHangVe = db.GIAHANGVEs.SingleOrDefault(g => g.MACB == item.MACB && g.MAHANG == item.MAHANG);
                    if (giaHangVe != null)
                    {
                        giaHangVe.SOLUONG_GHE = item.SOLUONG_GHE;
                    }
                }
                db.SubmitChanges();
                TempData["Success"] = "Cập nhật số lượng ghế thành công.";
            }
            else
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
            }

            return RedirectToAction("LoadChuyenBay");
        }


        public ActionResult LoadDonDatVe()
        {
            List<DONDATVE> list = db.DONDATVEs.Select(t => t).ToList<DONDATVE>();
            return View(list);
        }


        public ActionResult DuyetDon(string id)
        {
            var don = db.DONDATVEs.Where(t=>t.MADON == id).FirstOrDefault();
            if (don != null && don.TINHTRANG == "Đang chờ xử lý")
            {
                don.TINHTRANG = "Đã duyệt";
                db.SubmitChanges();
                
            }
            return RedirectToAction("LoadDonDatVe");
        }

        public ActionResult HuyDon(string id)
        {
            var don = db.DONDATVEs.Where(t => t.MADON == id).FirstOrDefault();
            if (don != null && don.TINHTRANG == "Đang chờ xử lý")
            {
                don.TINHTRANG = "Đã hủy";
                db.SubmitChanges();
            }
            return RedirectToAction("DanhSachDonDatVe");
        }


        // Detail Ve
        public ActionResult Detail(string id)
        {
            List<CHITIET_VE> list = db.CHITIET_VEs.Where(t => t.MADON == id).ToList<CHITIET_VE>();
            return View(list);
        }

        public ActionResult Check(string id)
        {
            var chuyenBay = db.CHUYENBAYs.SingleOrDefault(cb => cb.MACB == id);
            if (chuyenBay == null)
            {
                TempData["Error"] = "Chuyến bay không tồn tại.";
                return RedirectToAction("LoadChuyenBay");
            }

            // Lấy danh sách các hạng vé của chuyến bay
            var giaHangVeList = db.GIAHANGVEs.Where(g => g.MACB == id).ToList();
            return View(giaHangVeList);
        }


        // Xóa vé
        public ActionResult Delete(string id)
        {
            // Tìm đơn đặt vé cần xóa
            var donDatVe = db.DONDATVEs.SingleOrDefault(dv => dv.MADON == id);
            if (donDatVe == null || donDatVe.TINHTRANG == "Đã duyệt")
            {
                TempData["Error"] = "Không thể xóa đơn đặt vé.";
                return RedirectToAction("LoadDonDatVe");
            }

            // Kiểm tra xem có chi tiết vé liên quan hay không
            var chiTietVeList = db.CHITIET_VEs.Where(ct => ct.MADON == id).ToList();
            if (chiTietVeList.Any())
            {
                // Nếu có, xóa các chi tiết vé liên quan
                db.CHITIET_VEs.DeleteAllOnSubmit(chiTietVeList);
            }

            // Xóa đơn đặt vé
            db.DONDATVEs.DeleteOnSubmit(donDatVe);

            // Lưu thay đổi
            try
            {
                db.SubmitChanges();
                TempData["Success"] = "Xóa đơn đặt vé thành công.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi xóa đơn đặt vé: " + ex.Message;
            }

            return RedirectToAction("LoadDonDatVe");
        }

        public ActionResult LoadHanhKhach()
        {
            List<KHACHHANG> list = db.KHACHHANGs.Select(t => t).ToList<KHACHHANG>();

            return View(list);
        }

        public ActionResult LoadTaiKhoan()
        {
            List<TAIKHOAN> list = db.TAIKHOANs.Select(t => t).ToList<TAIKHOAN>();
            return View(list);
        }



    }
}
