namespace Servicio.Dtos
{
    public class Tramite
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int CiudadanoId { get; set; }
    }
}
