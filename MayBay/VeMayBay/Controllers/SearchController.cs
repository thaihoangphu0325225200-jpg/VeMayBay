using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeMayBay.Models;

namespace VeMayBay.Controllers
{
    public class SearchController : Controller
    {
        //
        // GET: /Search/
        QL_VEMAYBAYDataContext db = new QL_VEMAYBAYDataContext("Data Source=LAPTOP-E9TTDB4H\\SQLEXPRESS;Initial Catalog=QL_VEMAYBAYFINAL;Integrated Security=True;");
        public ActionResult Index()
        {
            return View();
        }

        
        
    }
}
