using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Entities
{
    public class EmpleadoListCLS
    {
        public int Num_Empl { get; set; }
        public string Nombre { get; set; } = null!;
        public string Cargo { get; set; } = null!;
        public int Edad { get; set; }
        public DateOnly Fecha_Contra { get; set; }
        public int Cuota { get; set; }
        public int Ventas { get; set; }

        public string nombreCiudad { get; set; } = string.Empty;

        public string nombreJefe { get; set; } = string.Empty;
    }
}
