using Servicio.Dtos;
using Servicio.Models;
using System.Linq;

namespace Servicio.ReporteReglaDeNegocio
{
    public class Reporte
    {

        public List<object> ObtenerReporteCritico(List<Ciudadano> ciudadanos, List<Tramite> tramites)
        {
            var fechaActual = DateTime.Now;

            // ESCRIBE TU CÓDIGO LINQ AQUÍ
            var resultado = from t in tramites
                            join c in ciudadanos on t.CiudadanoId equals c.Id
                            where (fechaActual - t.FechaCreacion).TotalDays > 30
                            select new
                            {
                                TramiteId = t.Id,
                                Titulo = t.Titulo,
                                FechaCreacion = t.FechaCreacion,
                                CiudadanoNombre = c.Nombre
                            };

            return resultado.ToList<object>();
        }
    }
}
