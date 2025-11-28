using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VeMayBay.Models
{
    public partial class CHUYENBAY
    {
        public virtual SANBAY SanBayDi { get; set; }
        public virtual SANBAY SanBayDen { get; set; }
    }
}