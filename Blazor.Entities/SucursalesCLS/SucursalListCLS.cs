using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Entities.SucursalesCLS
{
    public class SucursalListCLS
    {
        public int CodigoSucursal { get; set; }

        public string nombreCiudad { get; set; } = string.Empty;

        public string Region { get; set; } = null!;

        public string nombreJefe { get; set; } = string.Empty;

        public int ObjetivoVentas { get; set; }

        public int VentasReales { get; set; }
    }
}
