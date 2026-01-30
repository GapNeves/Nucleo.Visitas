using Nucleo.Visitas.Domain.Enums;

namespace Nucleo.Visitas.Domain.Entities
{
    public class Imovel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Endereco { get; set; }
        public string Cidade { get; set; }
        public decimal Preco { get; set; }
        public Status.StatusImovel Status { get; set; }
        public DateTime DataCriacao { get; set; }

        public ICollection<Visita> Visitas { get; set; }

        public Imovel(string titulo, string endereco, string cidade, decimal preco)
        {
            Titulo = titulo;
            Endereco = endereco;
            Cidade = cidade;
            Preco = preco;
            Status = Enums.Status.StatusImovel.Ativo;
            DataCriacao = DateTime.Now;
        }

        public bool PodeAgendarVisita()
        {
            return Status == Enums.Status.StatusImovel.Ativo;
        }

        public void Desativar()
        {
            Status = Enums.Status.StatusImovel.Inativo;
        }
    }
}
