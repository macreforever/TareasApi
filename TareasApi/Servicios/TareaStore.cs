using TareasApi.Models;

namespace TareasApi.Servicios
{
    public class TareaStore
    {
        private readonly List<Tarea> _tareas = [
        new Tarea { Id = 1, Titulo = "Tarea 1", Estado = "Pendiente", Fecha = DateTime.Now }
        ];
        private int _siguienteId = 2;

        public Task<Tarea> Crear(string titulo, CancellationToken ct) {
            var tarea = new Tarea
            {
                Id = _siguienteId++,
                Titulo = titulo.Trim(),
                Estado =  "Pendiente",
                Fecha = DateTime.UtcNow
            };
            _tareas.Add(tarea);
            return Task.FromResult(tarea);
        }

        public Task<IReadOnlyList<Tarea>> Listar(CancellationToken ct)
        {
            return Task.FromResult<IReadOnlyList<Tarea>>(_tareas.ToList());
        }
        public Task<Tarea?> Obtener(int id, CancellationToken ct)
        {
            Tarea? tarea = _tareas.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(tarea);

        }
    }
}
