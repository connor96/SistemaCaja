namespace CajaSistema.Models
{
    public class UbicacionAlumnoBusqueda
    {
        public string? idPersona { get; set; }
        public string? fullname { get; set; }
        public string? examen { get; set; }
        public int deudaEstado { get; set; }
        public decimal deudaMonto { get; set; }
        public int mora { get; set; }
        public int pendiente { get; set; }
    }
}
