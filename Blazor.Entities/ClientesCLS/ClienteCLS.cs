using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Entities.ClientesCLS
{
    public class ClienteCLS
    {

        public int CodigoCliente { get; set; }


        public string NombreCliente { get; set; } = null!;


        public string NombreRepresentante { get; set; }

        public int LimiteCreditos { get; set; }
    }
}
