using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace swcinestar.Controller
{
    public class CinestarController
    {
        Db db = new Db("cnCinestarSmartAsp");

        internal DataSet getCine(string id)
        {
            db.Sentencia("sp_getCine " + id);
            return db.getDataSet();
        }

        internal DataSet getCines()
        {
            db.Sentencia("sp_getCines");
            return db.getDataSet();
        }

        internal DataSet getPelicula(int id)
        {
            db.Sentencia("sp_getPelicula " + id);
            return db.getDataSet();
        }

        internal DataSet getPeliculas(string estado)
        {
            int idEstado = (estado == "cartelera") ? 1 : 2;
            db.Sentencia("sp_getPeliculas " + idEstado);
            return db.getDataSet();
        }
    }
}