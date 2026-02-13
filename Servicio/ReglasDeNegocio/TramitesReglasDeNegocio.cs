using Servicio.Context;
using Servicio.Dtos;
using Microsoft.EntityFrameworkCore;


namespace Servicio.ReglasDeNegocio
{
    public class TramitesReglasDeNegocio
    {
        public TramitesReglasDeNegocio(AppDbContext appDbContext)
        {

            _appDbContext = appDbContext;



        }
        private readonly AppDbContext _appDbContext;

        public async Task<List<TramitesDtos>> ObtenerTramitesAsync()
        {
            var tramites = await _appDbContext.Tramites
         .Select(m => new TramitesDtos
         {
             id = m.Id,
             titulo = m.Titulo,
             fechaCreacion = m.FechaCreacion,
             ciudadanoId = m.CiudadanoId
         })
         .ToListAsync();

            return tramites;
        }

        public async Task ObtenerTituloAsync()
        {
            var tramites = await _appDbContext.Tramites
         .Select(m => new TramitesDtos
         {
             id = m.Id,
             titulo = m.Titulo,
             fechaCreacion = m.FechaCreacion,
             ciudadanoId = m.CiudadanoId
         })
         .ToListAsync();
            foreach (var tramite in tramites)
            {
                Console.WriteLine(tramite.titulo);
            }
        }

        public async Task<List<TramitesDtos>> BuscarTramiteAsync(string titulo)
        {
            {
                var tramites = await _appDbContext.Tramites
             .Where(m => m.Titulo.Contains(titulo))
             .Select(m => new TramitesDtos
             {
                 id = m.Id,
                 titulo = m.Titulo,
                 fechaCreacion = m.FechaCreacion,
                 ciudadanoId = m.CiudadanoId
             })
             .ToListAsync();
                return tramites;
            }
        }

        public async Task<TramitesDtos> CrearTramiteAsync(TramitesDtos dto)
        {
            var entidad = new Tramite
            {
                Titulo = dto.titulo,
                FechaCreacion = dto.fechaCreacion,
                CiudadanoId = dto.ciudadanoId
            };
            _appDbContext.Tramites.Add(entidad);
            await _appDbContext.SaveChangesAsync();
            return new TramitesDtos
            {
                id = entidad.Id,
                titulo = entidad.Titulo,
                fechaCreacion = entidad.FechaCreacion,
                ciudadanoId = entidad.CiudadanoId
            };
        }

        public async Task<TramitesDtos?> ActualizarTramitesAsync(TramitesDtos dto)
        {
            // 1. Validación preventiva
            if (dto == null || dto.id <= 0)
                throw new ArgumentException("Los datos del alumno no son válidos.");

            try
            {
                // 2. Buscamos la entidad incluyendo relaciones necesarias
                var entidad = await _appDbContext.Tramites
                    .FirstOrDefaultAsync(a => a.Id == dto.id);

                if (entidad == null) return null;

                // 3. Actualizamos los campos de la entidad con los datos del DTO
                entidad.Titulo = dto.titulo;
                entidad.FechaCreacion = dto.fechaCreacion;
                entidad.CiudadanoId = dto.ciudadanoId;



                await _appDbContext.SaveChangesAsync();

                // 7. Retornar el DTO actualizado (usando los datos frescos de la entidad)
                return new TramitesDtos
                {
                    id = entidad.Id,
                    titulo = entidad.Titulo,
                    fechaCreacion = entidad.FechaCreacion,
                    ciudadanoId = entidad.CiudadanoId

                };
            }
            catch (DbUpdateException ex)
            {
                // Error específico de base de datos (ej. email duplicado)
                // Aquí podrías usar un Logger: _logger.LogError(ex, "Error al actualizar alumno");
                throw new Exception("No se pudo actualizar el registro en la base de datos.");
            }
        }
        public async Task EliminarTramiteAsync(int id)
        {
            var tramite = await _appDbContext.Tramites.FindAsync(id);
            if (tramite != null)
            {
                _appDbContext.Tramites.Remove(tramite);
                await _appDbContext.SaveChangesAsync();
            }
        }
    }
}
