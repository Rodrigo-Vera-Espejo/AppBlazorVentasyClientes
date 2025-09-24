using Blazor.Entities;

namespace Form.Ventas.Services
{
    public class EmpleadoService
    {
        private List<EmpleadoListCLS> lista;
        private CiudadService ciudadService;
        private JefeService jefeService;
        public EmpleadoService(CiudadService _ciudadservice, JefeService _jefeservice)
        {
            ciudadService = _ciudadservice;
            jefeService = _jefeservice;
            lista = new List<EmpleadoListCLS>();
            lista.Add(new EmpleadoListCLS { Num_Empl = 1, Nombre = "Juan", Cargo = "Vendedor", Cuota = 1000, Edad = 32, Fecha_Contra = DateOnly.MaxValue, Ventas = 100, nombreCiudad = "La Paz", nombreJefe = "Rodrigo" });
            lista.Add(new EmpleadoListCLS { Num_Empl = 2, Nombre = "Pedro", Cargo = "Administrador", Cuota = 2000, Edad = 25, Fecha_Contra = DateOnly.MinValue, Ventas = 50, nombreCiudad = "Cochabamba", nombreJefe = "Boris" });
        }

        public List<EmpleadoListCLS>    listarEmpleados()
        {
            return lista;
        }

        public void eliminarEmpleado(int numEmp)
        {
            var listaQueda = lista.Where(p => p.Num_Empl != numEmp).ToList();
            lista = listaQueda;
        }

        public EmpleadoFormCLS recuperarEmpleado (int numEmp)
        {
            var obj = lista.Where(p => p.Num_Empl == numEmp).FirstOrDefault();
            if(obj != null)
            {
                return new EmpleadoFormCLS { Num_Empl = obj.Num_Empl, Nombre = obj.Nombre, Cargo = obj.Cargo, Cuota = obj.Cuota, Edad = obj.Edad, Fecha_Contra= obj.Fecha_Contra, Ventas = obj.Ventas,
                idCiudad = ciudadService.obtenerIDCiudad(obj.nombreCiudad), 
                idJefe = jefeService.obtenerIDJefe(obj.nombreJefe)};
                
            }
            else
            {
                return new EmpleadoFormCLS();
            }
        }
        public void editarEmpleado (EmpleadoFormCLS oEmpleadoFormCLS)
        {
            var empleado = lista.FirstOrDefault(p => p.Num_Empl == oEmpleadoFormCLS.Num_Empl);
            if(empleado != null)
            {
                empleado.Nombre = oEmpleadoFormCLS.Nombre;
                empleado.Cargo = oEmpleadoFormCLS.Cargo;
                empleado.Edad = oEmpleadoFormCLS.Edad;
                empleado.Fecha_Contra = oEmpleadoFormCLS.Fecha_Contra;
                empleado.Cuota = oEmpleadoFormCLS.Cuota;
                empleado.Ventas = oEmpleadoFormCLS.Ventas;
                
            }
        }

        public void guardarEmpleado(EmpleadoFormCLS oEmpleadoFormCLS)
        {
            int idEmpleado = lista.Select(p => p.Num_Empl).Max() + 1;
            lista.Add(new EmpleadoListCLS { Num_Empl = idEmpleado, Nombre = oEmpleadoFormCLS.Nombre, Cargo = oEmpleadoFormCLS.Cargo, Cuota = oEmpleadoFormCLS.Cuota, Edad = oEmpleadoFormCLS.Edad, Fecha_Contra = oEmpleadoFormCLS.Fecha_Contra, Ventas = oEmpleadoFormCLS.Ventas,
            nombreCiudad = ciudadService.obtenerNombreCiudad(oEmpleadoFormCLS.idCiudad),
            nombreJefe = jefeService.obtenerNombreJefe(oEmpleadoFormCLS.idJefe)});
        }

        public List<EmpleadoListCLS> filtrarEmpleados(string nombre)
        {
            List<EmpleadoListCLS> l = listarEmpleados();
            if(nombre == "")
            {
                return l;
            }
            else
            {
                List<EmpleadoListCLS> listafiltrada = l.Where(p => p.Nombre.ToUpper().Contains(nombre.ToUpper())).ToList();
                return listafiltrada;
            }
        }

        public event Func<string, Task> OnSearch = delegate { return Task.CompletedTask; };
        public async Task notificarBusqueda(string nombre)
        {
            if(OnSearch != null)
            {
                await OnSearch.Invoke(nombre);
            }
        }
    }
}
