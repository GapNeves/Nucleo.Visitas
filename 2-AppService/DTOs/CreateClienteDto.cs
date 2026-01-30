using System;
using System.Collections.Generic;
using System.Text;

namespace Nucleo.Visitas.AppService.DTOs
{
    public class CreateClienteDto
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    }
}
