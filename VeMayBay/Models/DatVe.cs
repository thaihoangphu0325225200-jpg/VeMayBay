using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VeMayBay.Models
{
    public class DatVe
    {
        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=DESKTOP-M06NSST\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;TrustServerCertificate=True");
        public string MaCB { get; set; }
        public string TenCB { get; set; }

        public DateTime NgayBay { get; set; }
        public string gioKhoiHanh { get; set; }
        public string gioHaCanh { get; set; }
        public string MaHang { get; set; }

        public float DV_BaoHiem { get; set; }
        public int HanhLy { get; set; }
        public float GiaVe { get; set; }
        public float TongTien { get; set; }


        

        public string TinhTrang { get; set; }
        public int SoVeNguoiLon { get; set; }
        public int SoVeTreEm { get; set; }
        public int SoVeTreEmDuoi2 { get; set; }

        public float ThanhTien 
        {
            get { return (SoVeNguoiLon + SoVeTreEm + SoVeTreEmDuoi2) * GiaVe + DV_BaoHiem + HanhLy; }
        }


        public List<HanhKhach> HanhKhachNguoiLon { get; set; }
        public List<HanhKhach> HanhKhachTreEm { get; set; }
        public List<HanhKhach> HanhKhachTreEmDuoi2 { get; set; }
        public CHUYENBAY ChuyenBayDi { get; set; } // Chuyến bay đi
        public CHUYENBAY ChuyenBayVe { get; set; } // Chuyến bay về
        
        public DatVe()
        {
            
        }
    }
}