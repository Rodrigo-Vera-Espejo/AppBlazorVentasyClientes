using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blazor.Entities.ClientesCLS
{
    public class ClienteFormCLS
    {
        [Required(ErrorMessage = "El número de empleado es requerido.")]
        [Range(0, int.MaxValue, ErrorMessage = "El número de cliente debe ser un número entero positivo.")]
        public int CodigoCliente { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string NombreCliente { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un representante")]
        public int idRepresentante { get; set; }

        [Required(ErrorMessage = "Los creditos son requeridas.")]
        [Range(1, int.MaxValue, ErrorMessage = "Los creditos deben ser un número entero positivo.")]
        public int LimiteCreditos { get; set; }
    }
}
