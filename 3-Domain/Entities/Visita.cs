using System;
using System.Collections.Generic;
using System.Text;
using Nucleo.Visitas.Domain.Enums;

namespace Nucleo.Visitas.Domain.Entities
{
    public class Visita
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int ImovelId { get; set; }
        public DateTime DataHora { get; set; }
        public string Observacoes { get; set; }
        public Status.StatusVisita Status { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataRealizacao { get; set; }
        public string? FeedbackCliente { get; set; }
        public bool? FoiAlugado { get; set; }
        public string? MotivoCancelamento { get; set; }

        public Cliente Cliente { get; set; }
        public Imovel Imovel { get; set; }

        public Visita()
        {
        }

        public Visita(int clienteId, int imovelId, DateTime dataHora, string observacoes)
        {
            if (dataHora < DateTime.UtcNow)
                throw new ArgumentException("A data e hora da visita não podem estar no passado.", nameof(dataHora));

            ClienteId = clienteId;
            ImovelId = imovelId;
            DataHora = dataHora;
            Observacoes = observacoes;
            Status = Enums.Status.StatusVisita.Agendada;
            DataCriacao = DateTime.Now;
        }

        public void Marcar(string? feedback, bool? foiAlugado)
        {
            if (Status != Enums.Status.StatusVisita.Agendada)
                throw new InvalidOperationException("A visita só pode ser marcada se estiver agendada.");

            Status = Enums.Status.StatusVisita.Realizada;
            DataRealizacao = DateTime.Now;
            FeedbackCliente = feedback;
            FoiAlugado = foiAlugado;
        }

        public void Cancelar(string motivoCancelamento)
        {
            if (Status != Enums.Status.StatusVisita.Agendada)
                throw new InvalidOperationException("A visita só pode ser cancelada se estiver agendada.");

            if (string.IsNullOrWhiteSpace(motivoCancelamento))
                throw new ArgumentException("O motivo do cancelamento deve ser fornecido.", nameof(motivoCancelamento));

            Status = Enums.Status.StatusVisita.Cancelada;
            MotivoCancelamento = motivoCancelamento;
        }
    }
}
