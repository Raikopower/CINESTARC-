using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace swcinestar.Controller
{
    public class CinesController : System.Web.Mvc.Controller
    {
        private readonly CinestarController svc = new CinestarController();

        public ActionResult Index()
        {
            var ds = svc.getCines();
            return View(ds);
        }

        public ActionResult Detalle(int id)
        {
            var ds = svc.getCine(id.ToString());
            return View(ds);
        }
    }
}