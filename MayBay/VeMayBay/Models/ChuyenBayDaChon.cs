using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VeMayBay.Models
{
    public class ChuyenBayDaChon
    {
        public string ChuyenBayId { get; set; }
        public string ChuyenBayName { get; set; }
        public string ThoiLuong { get; set; }
        public string SanBayDi { get; set; }
        public string SanBayDen { get; set; }

        public DateTime NgayBay { get; set; }

        public string HangVeId { get; set; }
        public string HangVeName { get; set; }
        public float GiaVe { get; set; }
        public string GioKhoiHanh { get; set; }
        public string GioHaCanh { get; set; }



        public int SoLuongHanhKhach { get; set; }
        public float TongTien { get; set; }

        public List<HanhKhach> Passengers { get; set; }
    }
}