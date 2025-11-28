using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;
namespace VeMayBay.Controllers
{
    public class MuaVeController : Controller
    {
        //
        // GET: /MuaVe/

        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult LoadThongTin()
        {
            List<KHUVUC> lst1 = db.KHUVUCs.Select(t => t).ToList<KHUVUC>();
            ViewData["KhuVuc"] = lst1;

            List<QUOCGIA> lst2 = db.QUOCGIAs.Select(t => t).ToList<QUOCGIA>();
            ViewData["QuocGia"] = lst2;

            List<THANHPHO> lst3 = db.THANHPHOs.Select(t => t).ToList<THANHPHO>();
            ViewData["ThanhPho"] = lst3;

            List<SANBAY> lst4 = db.SANBAYs.Select(t => t).ToList<SANBAY>();
            ViewData["SanBay"] = lst4;
            return View();
            //return View(lst1);
        }

        public ActionResult LoadGiaHangVe()
        {

            return View();
        }

        static string  ngayditest;
        static string ngayvetest;
        static int tong = 0;
        int a = 0;
        [HttpGet]

        //public ActionResult ChuyenBayTimDuoc(string from, string to, DateTime? ngaydi, DateTime? ngayve, string tripType, int adults, int children, int infants)


        public ActionResult ChuyenBayTimDuoc(string from, string to, DateTime? ngaydi, DateTime? ngayve, string tripType, int adults, int children, int infants)
        {
            if (from == null || to == null || ngaydi == null || adults == 0)
            {
                return RedirectToAction("LoadThongTin", "MuaVe");
            }    
            ngayditest = ngaydi.ToString();
            ngayvetest = ngayve.ToString();
         
            int soLuongNguoiLon = adults; 
            int soLuongTreEm = children;   
            int soLuongTreEmDuoi2Tuoi = infants;  

            DatVe dve = new DatVe();
            dve.SoVeNguoiLon = adults;
            dve.SoVeTreEm = children;
            dve.SoVeTreEmDuoi2 = infants;
            Session["adults"] = adults;
            Session["children"] = children;
            Session["infants"] = infants;

            int tongSoHanhKhach = soLuongNguoiLon + soLuongTreEm + soLuongTreEmDuoi2Tuoi;
            tong = tongSoHanhKhach;
          

          
            ViewData["TongSoHanhKhach"] = tongSoHanhKhach;
            Session["TongHK"] = tongSoHanhKhach;
        
            List<CHUYENBAY> list1 = new List<CHUYENBAY>();
            List<CHUYENBAY> list2 = new List<CHUYENBAY>();

            if (!string.IsNullOrEmpty(to))
            {
                //from = from.Trim();
                from = from.Trim().Substring(from.IndexOf("(") + 1, 3);
                to = to.Trim().Substring(to.IndexOf("(") + 1, 3);
                var maSanBayDi = db.SANBAYs.Where(t => t.MASB == from).Select(t => t.ID_SB).FirstOrDefault();
                var maSanBayDen = db.SANBAYs.Where(t => t.MASB == to).Select(t => t.ID_SB).FirstOrDefault();
                list1 = db.CHUYENBAYs.Where(t => t.ID_SB_DI == maSanBayDi && t.ID_SB_DEN == maSanBayDen && t.NGAYBAY == ngaydi).ToList();
                list2 = db.CHUYENBAYs.Where(t => t.ID_SB_DI == maSanBayDen && t.ID_SB_DEN == maSanBayDi && t.NGAYBAY == ngayve).ToList();
            }

         
            string formattedNgayDi = ngaydi.HasValue ? ngaydi.Value.ToString("dddd, dd MMMM, yyyy", new System.Globalization.CultureInfo("vi-VN")) : "";
            string formattedNgayVe = ngayve.HasValue ? ngayve.Value.ToString("dddd, dd MMMM, yyyy", new System.Globalization.CultureInfo("vi-VN")) : "";
            var giaHangVeList = db.GIAHANGVEs.ToList();
            TempData["GiaHangVeList"] = giaHangVeList;
            ViewData["GiaHangVeList"] = giaHangVeList;

            ViewBag.NgayDi = formattedNgayDi;
            ViewBag.NgayVe = formattedNgayVe;
            if(tripType == "MotChieu")
            {
                a = 1;
                TempData["a"] = a;
                if (list1.Count() == 0)
                {
                    ViewBag.Message = "Không tìm thấy chuyến bay phù hợp";
                }
                ViewData["ChuyenDi"] = list1;
                ViewData["loaive"] = "MotChieu";
            }


            if(tripType == "KhuHoi")
            {
                a = 2;
                TempData["a"] = a;
                if (list1.Count() == 0)
                {
                    ViewBag.Message = "Không tìm thấy chuyến bay phù hợp";
                }
                if (list2.Count() == 0)
                {
                    ViewBag.Message = "Không tìm thấy chuyến bay phù hợp";
                }
                ViewData["ChuyenDi"] = list1;

                TempData["ChuyenVe"] = list2;
                ViewData["loaive"] = "KhuHoi";
            }
            
            
            //List<CHUYENBAY> list = new List<CHUYENBAY>();
      
            return View();

        }

        public ActionResult XacNhan(string chuyenBayIds, string HangIds)
        {
           
            var chuyenBay = db.CHUYENBAYs.FirstOrDefault(cb => cb.MACB == chuyenBayIds);
            var hangVe = db.GIAHANGVEs.FirstOrDefault(g => g.MAHANG == HangIds && g.MACB == chuyenBayIds);

          
            SANBAY sanBayDi = db.SANBAYs.FirstOrDefault(sb => sb.ID_SB == chuyenBay.ID_SB_DI);
            SANBAY sanBayDen = db.SANBAYs.FirstOrDefault(sb => sb.ID_SB == chuyenBay.ID_SB_DEN);
       
            ChuyenBayDaChon flightSelection = new ChuyenBayDaChon
            {
                ChuyenBayId = chuyenBay.MACB,
                HangVeId = hangVe.MAHANG,
                ChuyenBayName = chuyenBay.TENCB,
                HangVeName = hangVe.HANGVE.TENHANG,
                GiaVe = (float)hangVe.GIAVE,
                SoLuongHanhKhach = tong,
                TongTien = (float)hangVe.GIAVE*tong,
                ThoiLuong = chuyenBay.THOILUONGBAY,
                NgayBay = (DateTime)chuyenBay.NGAYBAY,
                //SanBayDi = chuyenBay.ID_SB_DI,
                //SanBayDen = chuyenBay.ID_SB_DEN,
                SanBayDi = sanBayDi.TENSB,  
                SanBayDen = sanBayDen.TENSB, 
                GioKhoiHanh = chuyenBay.GIO_KHOIHANH.ToString(),
                GioHaCanh = chuyenBay.GIO_HACANH.ToString()

            };
            Session["ChuyenBayDaChon"] = flightSelection;
           
            return View(flightSelection);
        }

        public ChuyenBayDaChon LayChuyenBay()
        {
            ChuyenBayDaChon CB = Session["ChuyenBayDaChon"] as ChuyenBayDaChon;
            return CB;
        }


        public ActionResult XacNhanDatVe(List<HanhKhach> hk)
        {
            return View();
        }


        public ActionResult ThongTinCB()
        {
            ChuyenBayDaChon CB = LayChuyenBay();
            return View(CB);
        }

        
        public ActionResult ThongTinHanhKhach()
        {
            return View();
        }

        [HttpPost]
        public ActionResult XacNhanThongTinHK(List<HanhKhach> hanhKhachs)
        {
            if (!ModelState.IsValid)
            {
                // Nếu có lỗi validate → quay lại view và truyền lại danh sách hành khách để hiển thị lỗi
                return View("ThongTinHanhKhach", hanhKhachs);
            }

            Session["ListHanhKhach"] = hanhKhachs;

            return RedirectToAction("XacNhanCuoi", "MuaVe");
        }

        public ActionResult XacNhanCuoi()
        {
            ChuyenBayDaChon cb = Session["ChuyenBayDaChon"] as ChuyenBayDaChon;
            List<HanhKhach> list = Session["ListHanhKhach"] as List<HanhKhach>;

            if (cb != null && list != null)
            {
               
                float tongTienChuyenBay = cb.TongTien;

                
                float tongPhiHanhLy = list.Sum(hk => hk.KienHanhLy * 30000);

            
                float tongThanhTien = tongTienChuyenBay + tongPhiHanhLy;

               
                Session["TongThanhTien"] = tongThanhTien;
            }
            
           
            return View();
        }
        
        public ActionResult Dat()
        {

            if (Session["User"] == null)
            {
                return RedirectToAction("DangNhap", "DangNhap");
            }

            ChuyenBayDaChon cb = Session["ChuyenBayDaChon"] as ChuyenBayDaChon;
            List<HanhKhach> list = Session["ListHanhKhach"] as List<HanhKhach>;

            DONDATVE ddv = new DONDATVE();
         
            string ngayThangNam = DateTime.Now.ToString("yyyyMMdd"); 
            string soNgauNhien = new Random().Next(1000, 9999).ToString(); 
            ddv.MADON = ngayThangNam + soNgauNhien; 

            ddv.MATK = (int)Session["MaTK"];
            ddv.THOIGIANDAT = DateTime.Now;
            ddv.TINHTRANG = "Đang chờ xử lý";
            ddv.THANHTIEN = (float)Session["TongThanhTien"];

            db.DONDATVEs.InsertOnSubmit(ddv);

            foreach(HanhKhach item in list)
            {

               
                var giaHangVe = db.GIAHANGVEs.SingleOrDefault(g => g.MACB == cb.ChuyenBayId && g.MAHANG == cb.HangVeId);
                if (giaHangVe != null && giaHangVe.SOLUONG_GHE > 0)
                {
                    giaHangVe.SOLUONG_GHE -= 1;
                    db.SubmitChanges(); 
                }

                string c = DateTime.Now.ToString("yyyyMMdd"); 
                string d = new Random().Next(1, 999).ToString(); 
                KHACHHANG user = new KHACHHANG();
                user.MAKH = c + d;
                user.TENKH = item.HoTen;
                user.CCCD = item.CCCD;
                user.SDT = item.SDT;
                db.KHACHHANGs.InsertOnSubmit(user);

                string a = DateTime.Now.ToString("yyyyMMdd"); 
                string b = new Random().Next(1, 99).ToString(); 
                
                CHITIET_VE chitiet = new CHITIET_VE();

                chitiet.MADON = ddv.MADON;
                chitiet.MAVE = a + b;
                chitiet.MACB = cb.ChuyenBayId;
                chitiet.MAHANG = cb.HangVeId;
                chitiet.HANHLY = item.KienHanhLy;
                chitiet.GIAVE = cb.GiaVe;
                chitiet.TONGTIEN = cb.GiaVe + item.KienHanhLy * 30000;
                chitiet.MAKH = user.MAKH;
                db.CHITIET_VEs.InsertOnSubmit(chitiet);

                
            }
            db.SubmitChanges();
            return View();
        }

        
        //public ActionResult XacNhan(string chuyenBayIds, string HangIds, string gioHaCanh)
        //{
        //    int a = (int)TempData["a"];
        //    if (a == 1)
        //    {
        //        DatVe dv = new DatVe();
        //        dv.MaCB = chuyenBayIds;
        //        dv.MaHang = HangIds;
        //        dv.gioHaCanh = gioHaCanh;
        //        TempData["DatVe"] = dv;
        //        return RedirectToAction("DienThongTin", "MuaVe");
        //    }
        //    else
        //    {
        //        DatVe dvdi = new DatVe();
        //        dvdi.MaCB = chuyenBayIds;
        //        dvdi.MaHang = HangIds;
        //        dvdi.gioHaCanh = gioHaCanh;
        //        TempData["DatVeDi"] = dvdi;
        //        return RedirectToAction("ChonChuyenBayVe","MuaVe");
        //    }
            
        //}

        //public ActionResult ChonChuyenBayVe()
        //{
        //    List<CHUYENBAY> chuyenVeList = TempData["ChuyenVe"] as List<CHUYENBAY>;
        //    List<GIAHANGVE> giaHangVeList = TempData["GiaHangVeList"] as List<GIAHANGVE>;
        //    ViewData["GiaHangVeKhuHoi"] = giaHangVeList;
        //    //DatVe datVeDi = TempData["DatVeDi"] as DatVe;
        //    DatVe datVeDi = TempData["DatVeDi"] as DatVe;

            
        //    TempData.Keep("DatVeDi"); 

        //    ViewData["ChuyenBayVe"] = chuyenVeList;
        //    List<CHUYENBAY> listDaLoc = new List<CHUYENBAY>();
            
        //    foreach(var item in chuyenVeList)
        //    {
        //        
        //        if(ngayditest == ngayvetest)
        //        {
        //           
        //            TimeSpan gioKhoiHanh = TimeSpan.Parse(item.GIO_KHOIHANH.ToString());
        //            TimeSpan gioHaCanh = TimeSpan.Parse(datVeDi.gioHaCanh);
        //            TimeSpan soGio = gioKhoiHanh - gioHaCanh;

        //            double hours = soGio.TotalHours;
        //            if (hours > 2)
        //            {
        //                listDaLoc.Add(item);
        //            }

        //        }
        //        else
        //        {
        //            listDaLoc.Add(item);
        //        }

        //        //DateTime? ngayve = DateTime.Parse(ngayvetest);
        //        //string formattedNgayVe = ngayve.HasValue ? ngayve.Value.ToString("dddd, dd MMMM, yyyy", new System.Globalization.CultureInfo("vi-VN")) : "";
        //        //ViewBag.NgayVe = formattedNgayVe;
                

        //    }

           
        //    return View(listDaLoc);
        //}


        //public ActionResult XacNhanVeKhuHoi(string chuyenBayIds, string HangIds)
        //{
           
        //    var datVeDi = (DatVe)TempData["DatVeDi"];

        //    CHUYENBAY cbdi = db.CHUYENBAYs.Where(t => t.MACB == datVeDi.MaCB).FirstOrDefault();
        //    CHUYENBAY cbve = db.CHUYENBAYs.Where(t => t.MACB == chuyenBayIds).FirstOrDefault();
        //    DatVe dvve = new DatVe();
        //    dvve.MaCB = chuyenBayIds;
        //    dvve.MaHang = HangIds;

        //    dvve.ChuyenBayDi = cbdi;
        //    dvve.ChuyenBayVe = cbve;

        //    TempData["DatVeVe"] = dvve;

        //    ViewData["ChuyenDatDi"] = cbdi;
        //    ViewData["ChuyenDatVe"] = cbve;
        //    return View();



        //}


        //public ActionResult DienThongTin()
        //{
        //   
        //    DatVe dv = TempData["DatVe"] as DatVe;
        //    if (dv != null)
        //    {
        //        
        //        ViewBag.DatVe = dv;
        //    }
        //    return View(dv);
        //}

        //public ActionResult DienThongTinHanhKhach()
        //{
            
        //    return View();
            
        //}

        //public ActionResult XuLyThongTinHanhKhach(DatVe model)
        //{
        //    Session["HanhKhach"] = model;
        //    return RedirectToAction("DatVe", "MuaVe");
        //}

        //public ActionResult DatVe()
        //{
        //    
        //    var model = Session["HanhKhach"] as DatVe;

        //    // Nếu dữ liệu trong Session là null, khởi tạo đối tượng mặc định
        //    if (model == null)
        //    {
        //        model = new DatVe
        //        {
        //            ChuyenBayDi = new CHUYENBAY(),
        //            ChuyenBayVe = new CHUYENBAY(),
        //            HanhKhachNguoiLon = new List<HanhKhach>(),
        //            HanhKhachTreEm = new List<HanhKhach>(),
        //            HanhKhachTreEmDuoi2 = new List<HanhKhach>()
        //        };
        //    }

        //    
        //    return View(model);
        //}
    }
}
