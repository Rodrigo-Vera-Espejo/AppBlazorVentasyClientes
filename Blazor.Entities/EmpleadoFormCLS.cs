using System.ComponentModel.DataAnnotations;

namespace Blazor.Entities
{
    public class EmpleadoFormCLS
    {
        [Required(ErrorMessage = "El número de empleado es requerido.")]
        [Range(0, int.MaxValue, ErrorMessage = "El número de empleado debe ser un número entero positivo.")]
        public int Num_Empl { get; set; }

        [Required(ErrorMessage = "El nombre es requerido.")]
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El cargo es requerido.")]
        [MaxLength(50, ErrorMessage = "El cargo no puede superar los 50 caracteres.")]
        public string Cargo { get; set; } = null!;

        [Required(ErrorMessage = "La edad es requerida.")]
        [Range(18, int.MaxValue, ErrorMessage = "La edad debe ser mayor o igual a 18.")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "La fecha de contrato es requerida.")]
        [DataType(DataType.Date, ErrorMessage = "La fecha de contrato debe ser una fecha válida.")]
        public DateOnly Fecha_Contra { get; set; }

        [Required(ErrorMessage = "La cuota es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cuota debe ser un número entero positivo.")]
        public int Cuota { get; set; }

        [Required(ErrorMessage = "Las ventas son requeridas.")]
        [Range(1, int.MaxValue, ErrorMessage = "Las ventas deben ser un número entero positivo.")]
        public int Ventas { get; set; }

        [Range(1,int.MaxValue,ErrorMessage = "Debe seleccionar una ciudad")]
        public int idCiudad { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un jefe o director")]
        public int idJefe { get; set; }

    }
}
