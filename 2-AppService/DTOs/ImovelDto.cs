using System;
using System.Collections.Generic;
using System.Text;

namespace Nucleo.Visitas.AppService.DTOs
{
    public class ImovelDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Endereco { get; set; }
        public string Cidade { get; set; }
        public decimal Preco { get; set; }
        public int Status { get; set; }
    }
}
