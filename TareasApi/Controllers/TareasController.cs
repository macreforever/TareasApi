using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TareasApi.Models;
using TareasApi.Servicios;

namespace TareasApi.Controllers
{
    [Route("api/tareas")]
    [ApiController]
    public class TareasController : ControllerBase
    {
        private readonly TareaStore _store;

        public TareasController(TareaStore store) {
            _store = store;
        }
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Tarea>>>Listar(CancellationToken ct)
        {
            IReadOnlyList<Tarea> tareas = await _store.Listar(ct);
            return Ok(tareas);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Tarea>> Obtener(int id, CancellationToken ct)
        {
            Tarea? tarea = await _store.Obtener(id, ct);
            if (tarea is null)
            {
                return NotFound(new { mensaje = "La tarea no existe." });
            }
            return Ok(tarea);
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Tarea>> Crear([FromBody] CrearTareaRequest body, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(body.Titulo))
            {
                return BadRequest(new { mesaje = "El titulo es obligatorio" });
            }
            Tarea tarea = await _store.Crear(body.Titulo, ct);
            return CreatedAtAction(nameof(Obtener), new { id = tarea.Id }, tarea);  
            
        }

    }
}
