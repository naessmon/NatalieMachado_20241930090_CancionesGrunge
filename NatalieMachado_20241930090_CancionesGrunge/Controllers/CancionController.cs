using Microsoft.AspNetCore.Mvc;
using NatalieMachado_20241930090_CancionesGrunge.Application.DTOs;
using NatalieMachado_20241930090_CancionesGrunge.Application.Services;

namespace NatalieMachado_20241930090_CancionesGrunge.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CancionController : ControllerBase
    {
        private readonly CancionService _cancionService;

        public CancionController(CancionService cancionService)
        {
            _cancionService = cancionService;
        }

        /// GET: api/cancion
        /// Obtiene el listado de todas las canciones
        [HttpGet]
        public ActionResult<IEnumerable<CancionDto>> GetTodas()
        {
            try
            {
                var canciones = _cancionService.ObtenerTodas();
                return Ok(canciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener las canciones", error = ex.Message });
            }
        }

        /// GET: api/cancion/{id}
        /// Obtiene una canción por su Id
        [HttpGet("{id}")]
        public ActionResult<CancionDto> GetPorId(int id)
        {
            try
            {
                var cancion = _cancionService.ObtenerPorId(id);
                if (cancion == null)
                {
                    return NotFound(new { mensaje = $"La canción con Id {id} no existe" });
                }
                return Ok(cancion);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener la canción", error = ex.Message });
            }
        }

        /// POST: api/cancion
        /// Agrega una nueva canción a la lista
        [HttpPost]
        public ActionResult<CancionDto> Post([FromBody] CancionDto cancionDto)
        {
            try
            {
                if (cancionDto == null)
                {
                    return BadRequest(new { mensaje = "Los datos de la canción no pueden estar vacíos" });
                }

                var cancionCreada = _cancionService.Agregar(cancionDto);
                return CreatedAtAction(nameof(GetPorId), new { id = cancionCreada.Id }, cancionCreada);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = "Error de validación", error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al agregar la canción", error = ex.Message });
            }
        }

        /// PUT: api/cancion/{id}
        /// Actualiza una canción existente
        [HttpPut("{id}")]
        public ActionResult<CancionDto> Put(int id, [FromBody] CancionDto cancionDto)
        {
            try
            {
                if (cancionDto == null)
                {
                    return BadRequest(new { mensaje = "Los datos de la canción no pueden estar vacíos" });
                }

                var cancionActualizada = _cancionService.Actualizar(id, cancionDto);
                return Ok(cancionActualizada);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = "Error", error = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = "Error de validación", error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al actualizar la canción", error = ex.Message });
            }
        }

        /// DELETE: api/cancion/{id}
        /// Elimina una canción existente de la lista
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            try
            {
                _cancionService.Eliminar(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = "Error", error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar la canción", error = ex.Message });
            }
        }
    }
}
