using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace swcinestar.Controller
{
    public class PeliculasController : System.Web.Mvc.Controller
    {

        private readonly CinestarController svc = new CinestarController();

        public ActionResult Index(string id)
        {
            var ds = svc.getPeliculas(id ?? "cartelera");
            return View(ds);
        }

        public ActionResult Detalle(int id)
        {
            var ds = svc.getPelicula(id);
            return View(ds);
        }
    }
}