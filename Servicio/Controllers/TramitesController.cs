using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Servicio.Dtos;
using Servicio.Migrations;
using Servicio.ReglasDeNegocio;

namespace Servicio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TramitesController : ControllerBase
    {

        private readonly ILogger<TramitesController> _logger;
        private readonly TramitesReglasDeNegocio _tramiteService;
        // Constructor para inyección de dependencias
        public TramitesController(ILogger<TramitesController> logger, TramitesReglasDeNegocio tramiteService)
        {
            _logger = logger;
            _tramiteService = tramiteService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTramites()
        {
            try
            {
                var tramites = await _tramiteService.ObtenerTramitesAsync();
                return Ok(tramites);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener los trámites");
                return StatusCode(500, "Ocurrió un error interno al obtener los trámites.");
            }
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetTramiteById(int id)
        {
            // Aquí iría la lógica para obtener un trámite específico por su ID
            return Ok($"Trámite con ID: {id}");
        }

        [HttpPost]
        // 1. Usamos Task<IActionResult> para que sea asíncrono y no bloquee hilos
        public async Task<IActionResult> CreateTramite([FromBody] TramitesDtos nuevoTramiteDto)
        {
            // 2. Validación de entrada
            if (nuevoTramiteDto == null)
            {
                return BadRequest("El cuerpo del trámite no puede estar vacío.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Devuelve errores de validación (ej. campos requeridos)
            }

            try
            {
                // 3. Llamada al servicio (el método que corregimos antes)
                var resultado = await _tramiteService.CrearTramiteAsync(nuevoTramiteDto);

                // 4. Retorno correcto según el estándar REST
                // nameof(GetTramiteById) asegura que si cambias el nombre del método, el código no se rompa.
                return CreatedAtAction(nameof(GetTramiteById), new { id = resultado.id }, resultado);
            }
            catch (Exception ex)
            {
                // 5. Registro de error (Logging) y respuesta de fallo controlada
              //  _logger.LogError(ex, "Error al crear un trámite");
                return StatusCode(500, "Ocurrió un error interno al procesar el trámite.");
            }
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateTramite(int id, [FromBody] TramitesDtos tramiteActualizado)
        {
            try
            {
                tramiteActualizado.id = id;
                var resultado = await _tramiteService.ActualizarTramitesAsync(tramiteActualizado);

                if (resultado == null)
                {
                    return NotFound($"Trámite con ID: {id} no encontrado");
                }

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el trámite");
                return StatusCode(500, "Ocurrió un error interno al actualizar el trámite.");
            }
        }


        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteTramite(int id)
        {
            try
            {
                await _tramiteService.EliminarTramiteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el trámite");
                return StatusCode(500, "Ocurrió un error interno al eliminar el trámite.");
            }
        }
    }
}
