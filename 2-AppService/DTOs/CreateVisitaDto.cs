namespace Nucleo.Visitas.AppService.DTOs
{
    public class CreateVisitaDto
    {
        public int ClienteId { get; set; }
        public int ImovelId { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacao { get; set; }
    }
}
