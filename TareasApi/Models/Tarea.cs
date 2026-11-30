namespace TareasApi.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Estado { get; set; }
        public DateTime Fecha { get; set; }
    }

    public class CrearTareaRequest
    {
        public string? Titulo { get; set; }
       
    }
}
