using Microsoft.AspNetCore.Mvc;
using miApi.Models;
using miApi.Services;

namespace miApi.Controllers
{
    [ApiController]
    [Route("api/lanzamiento")]
    public class LanzamientoController : ControllerBase
    {
        private readonly LanzamientoService _servicio;

        public LanzamientoController(LanzamientoService servicio)
        {
            _servicio = servicio;
        }

        // sincroniza con spacex y guarda los nuevos
        [HttpGet("sincronizar")]
        public async Task<IActionResult> Sincronizar()
        {
            var (insertados, omitidos) = await _servicio.SincronizarDesdeSpaceXAsync();
            return Ok(new { mensaje = "Sincronizacion completada", insertados, omitidos });
        }

        // filtros opcionales por query string
        [HttpGet]
        public IActionResult ObtenerTodos(
            [FromQuery] string? id = null,
            [FromQuery] string? nombre = null,
            [FromQuery] bool? proximo = null,
            [FromQuery] DateTime? fecha = null,
            [FromQuery] bool? activo = null,
            [FromQuery] bool? exitoso = null,
            [FromQuery] int? numeroVuelo = null)
        {
            var lista = _servicio.ObtenerConFiltros(id, nombre, proximo, fecha, activo, exitoso, numeroVuelo);
            return Ok(new { total = lista.Count, datos = lista });
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(string id, [FromBody] LanzamientoActualizarDto datos)
        {
            var actualizado = _servicio.Actualizar(id, datos);
            if (actualizado == null) return NotFound($"No se encontro lanzamiento con ID {id}");

            return Ok(new { mensaje = "Actualizado", dato = actualizado });
        }

        // desactiva, no borra
        [HttpPatch("{id}/desactivar")]
        public IActionResult Desactivar(string id)
        {
            if (!_servicio.Desactivar(id))
                return NotFound($"No se encontro el lanzamiento {id} o ya estaba desactivado");

            return Ok(new { mensaje = $"Lanzamiento {id} desactivado", nota = "Para verlo usa ?activo=false" });
        }
    }
}
