using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Entities.SucursalesCLS
{
    public class SucursalFormCLS
    {
        [Required(ErrorMessage = "El número de la sucursal es requerido.")]
        [Range(0, int.MaxValue, ErrorMessage = "El número de sucursal debe ser un número entero positivo.")]
        public int CodigoSucursal { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una ciudad")]
        public int idCiudad { get; set; }

        [Required(ErrorMessage = "La region es requerido.")]
        [MaxLength(100, ErrorMessage = "La region no puede superar los 100 caracteres.")]
        public string Region { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un jefe o director")]
        public int idJefe { get; set; }

        [Required(ErrorMessage = "El objetivo de ventas son requeridas.")]
        [Range(1, int.MaxValue, ErrorMessage = "El objetivo de ventas deben ser un número entero positivo.")]
        public int ObjetivoVentas { get; set; }

        [Required(ErrorMessage = "Las ventas reales son requeridas.")]
        [Range(1, int.MaxValue, ErrorMessage = "Las ventas reales deben ser un número entero positivo.")]
        public int VentasReales { get; set; }
    }
}
