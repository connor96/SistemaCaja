namespace CajaSistema.Models
{
    public class AutorizacionLista
    {
        public int IdPromocionEdad { get; set; }
        public string? IdPersona { get; set; }
        public string? CodCurso { get; set; }
        public string? Periodo { get; set; }
        public string? Observacion { get; set; }
        public string? UsuarioAutorizacion { get; set; }
        public string? UsuarioRegistro { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string? rowguid { get; set; }
    }
}
