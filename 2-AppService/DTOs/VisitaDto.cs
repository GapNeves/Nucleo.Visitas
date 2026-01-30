using System;
using System.Collections.Generic;
using System.Text;

namespace Nucleo.Visitas.AppService.DTOs
{
    public class VisitaDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int ImovelId { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacoes { get; set; }
        public int Status { get; set; }
        public string? FeedbackCliente { get; set; }
        public bool? FoiAlugado { get; set; }
        public ClienteDto Cliente { get; set; }
        public ImovelDto Imovel { get; set; }
    }
}
