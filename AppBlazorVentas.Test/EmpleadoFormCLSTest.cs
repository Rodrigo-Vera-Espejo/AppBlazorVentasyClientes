using Blazor.Entities;
using System.ComponentModel.DataAnnotations;
using Xunit;
namespace AppBlazorVentas.Test
{
    public class EmpleadoFormCLSTest
    {
        private List<ValidationResult> validarModelo(object modelo)
        {
            var resultados = new List<ValidationResult>();
            var contexto = new ValidationContext(modelo, null, null);
            Validator.TryValidateObject(modelo, contexto, resultados, true);

            return resultados;
        }

 
      

        [Fact]
        public void ValidacionDebeFallarCuandoEdadEsMenorA18()
        {
            var empleado = new EmpleadoFormCLS
            {
                Num_Empl = 1,
                Nombre = "Juan Perez",
                Cargo = "Vendedor",
                Edad = 17, // Edad menor a 18
                Fecha_Contra = DateOnly.FromDateTime(DateTime.Now),
                Cuota = 10,
                Ventas = 5
            };
            var errores = validarModelo(empleado);
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("La edad debe ser mayor o igual a 18"));
        }

        [Fact]
        public void ValidarPasat()
        {
            var empleado = new EmpleadoFormCLS
            {
                Num_Empl = 1,
                Nombre = "Juan Perez",
                Cargo = "Vendedor",
                Edad = 25,
                Fecha_Contra = DateOnly.FromDateTime(DateTime.Now),
                Cuota = 10,
                Ventas = 5
            };
            var errores = validarModelo(empleado);
            Assert.Empty(errores); // No deberían haber errores
        }

    }
}