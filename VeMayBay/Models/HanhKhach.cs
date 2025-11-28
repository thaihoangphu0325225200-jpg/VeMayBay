using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace VeMayBay.Models
{
    public class HanhKhach
    {

        //[Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        //public string HoTen { get; set; }

        //[Required(ErrorMessage = "Vui lòng nhập căn cước công dân.")]
        //public string CCCD { get; set; }

        //[Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        //public string SDT { get; set; }

        //[Required(ErrorMessage = "Vui lòng nhập ngày sinh.")]
        //public DateTime NgaySinh { get; set; }
        //public int KienHanhLy { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự.")]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập căn cước công dân.")]
        [RegularExpression(@"^\d{9,12}$", ErrorMessage = "CCCD phải là số và có 9 đến 12 chữ số.")]
        public string CCCD { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [StringLength(15, ErrorMessage = "Số điện thoại tối đa 15 ký tự.")]
        public string SDT { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày sinh.")]
        [DataType(DataType.Date)]
        //[CustomDateValidation(ErrorMessage = "Ngày sinh không hợp lệ hoặc là ngày trong tương lai.")]
        public DateTime NgaySinh { get; set; }

        [Range(0, 10, ErrorMessage = "Số kiện hành lý phải từ 0 đến 10.")]
        public int KienHanhLy { get; set; }
    }
}