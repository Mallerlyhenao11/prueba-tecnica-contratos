namespace ProjectContratosApi.Models
{
    public class Contrato
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Entidad { get; set; } = string.Empty;
        public int Vigencia { get; set; }          
        public decimal Valor { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
