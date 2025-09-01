using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace swcinestar.Model
{
    public class Pelicula
    {
        #region Constructor

        public Pelicula(DataRow dr)
        {
            id = int.Parse(dr["id"].ToString());
            Titulo = dr["Titulo"].ToString();
            Link = dr["Link"].ToString();
            Sinopsis = dr["Sinopsis"].ToString();
            if (dr.ItemArray.Length == 4) return;
            FechaEstreno = dr["FechaEstreno"].ToString();
            Director = dr["Director"].ToString();
            Generos = dr["Generos"].ToString();
            idClasificacion = int.Parse(dr["idClasificacion"].ToString());
            idEstado = int.Parse(dr["idEstado"].ToString());
            Duracion = dr["Duracion"].ToString();
            Reparto = dr["Reparto"].ToString();
            Geneross = dr["Geneross"].ToString();
        }

        #endregion

        public int id { get; set; }
        public string Titulo { get; set; }
        public string FechaEstreno { get; set; }
        public string Director { get; set; }
        public string Generos { get; set; }
        public int idClasificacion { get; set; }
        public int idEstado { get; set; }
        public string Duracion { get; set; }
        public string Link { get; set; }
        public string Reparto { get; set; }
        public string Sinopsis { get; set; }
        public string Geneross { get; set; }
    }
}