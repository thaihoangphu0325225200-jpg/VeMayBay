using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace VeMayBay.Models
{
    public class DangNhap
    {


        public string tenDN;
        [Required(ErrorMessage = "Tên đăng nhập không được rỗng")]
        public string TenDN
        {
            get { return tenDN; }
            set { tenDN = value; }
        }

        public string matKhau;
        [Required(ErrorMessage = "Mật khẩu không được rỗng")]
        public string MatKhau
        {
            get { return matKhau; }
            set { matKhau = value; }
        }
    }
}