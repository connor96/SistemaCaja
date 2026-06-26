namespace CajaSistema.Models
{
    public class PeriodoMatriculaFrecuencia
    {
        public int idPeriodoMatriculaFrecuencia { get; set; }
        public int idPeriodoMatricula { get; set; }
        public int idFrecuencia { get; set; }
        public int idModalidad { get; set; }
        public DateTime fInicio { get; set; }
        public DateTime fFinal { get; set; }
    }
}
