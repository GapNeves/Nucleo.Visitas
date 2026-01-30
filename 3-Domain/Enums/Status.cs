
namespace Nucleo.Visitas.Domain.Enums
{
    public class Status
    {
        public enum  StatusImovel
        {
            Ativo = 1,
            Inativo = 2
        }

        public enum StatusVisita
        {
            Agendada = 1,
            Realizada = 2,
            Cancelada = 3
        }
    }
}
