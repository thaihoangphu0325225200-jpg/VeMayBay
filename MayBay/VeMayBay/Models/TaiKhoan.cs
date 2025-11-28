using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace VeMayBay.Models
{

    [MetadataType(typeof(TAIKHOANMETADATA))]
    public partial class TAIKHOAN
    {
        string xacThucMatKhau;
        [Required(ErrorMessage = "Mật khẩu không được rỗng")]
        public string XacThucMatKhau
        {
            get { return xacThucMatKhau; }
            set { xacThucMatKhau = value; }
        }
    }
    public class TAIKHOANMETADATA
    {
        public int MATK { get; set; }  // Mã khách hàng

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public string TENDN { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public string GIOITINH { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^(0|\+84)[0-9]{9}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string SDT { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
        public string EMAIL { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        public string MATKHAU { get; set; }

        //public string MatKhauXacNhan { get; set; }
       
    }
}