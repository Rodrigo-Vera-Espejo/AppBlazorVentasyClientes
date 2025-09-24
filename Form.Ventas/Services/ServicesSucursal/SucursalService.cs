using Blazor.Entities;
using Blazor.Entities.SucursalesCLS;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Form.Ventas.Services.ServicesSucursal
{
    public class SucursalService
    {
        private List<SucursalListCLS> lista;
        private CiudadService ciudadService;
        private JefeService jefeService;

        public SucursalService(CiudadService _ciudadService, JefeService _jefeService)
        {
            ciudadService = _ciudadService;
            jefeService = _jefeService;
            lista = new List<SucursalListCLS>();
            lista.Add(new SucursalListCLS
            {
                CodigoSucursal = 1,
                nombreCiudad = "La Paz",
                Region = "El alto",
                nombreJefe = "Rodrigo",
                ObjetivoVentas = 1000,
                VentasReales = 100
            });
            lista.Add(new SucursalListCLS
            {
                CodigoSucursal = 2,
                nombreCiudad = "Santa Cruz",
                Region = "San Jose de Chiquitos",
                nombreJefe = "Boris",
                ObjetivoVentas = 2000,
                VentasReales = 1052
            });

        }
        public List<SucursalListCLS> listaSucursal()
        {
            return lista;
        }
        public void eliminarSucursal(int codigoSucursal)
        {
            var listaQueda = lista.Where(p => p.CodigoSucursal != codigoSucursal).ToList();
            lista = listaQueda;
        }
        public SucursalFormCLS recuperarSucursal(int codSuc)
        {
            var obj = lista.Where(p => p.CodigoSucursal == codSuc).FirstOrDefault();
            if (obj != null)
            {
                return new SucursalFormCLS
                {
                    CodigoSucursal = obj.CodigoSucursal,
                    idCiudad = ciudadService.obtenerIDCiudad(obj.nombreCiudad),
                    Region = obj.Region,
                    idJefe = jefeService.obtenerIDJefe(obj.nombreJefe),
                    ObjetivoVentas = obj.ObjetivoVentas,
                    VentasReales = obj.VentasReales
                };
            }
            else
            {
                return new SucursalFormCLS();
            }
        }
        public void editarSucursal(SucursalFormCLS oSucursalFormCLS)
        {
            var sucursal = lista.FirstOrDefault(p => p.CodigoSucursal == oSucursalFormCLS.CodigoSucursal);
            if (sucursal != null)
            {
                sucursal.CodigoSucursal = oSucursalFormCLS.CodigoSucursal;
                sucursal.nombreCiudad = ciudadService.obtenerNombreCiudad(oSucursalFormCLS.idCiudad);
                sucursal.Region = oSucursalFormCLS.Region;
                sucursal.nombreJefe = jefeService.obtenerNombreJefe(oSucursalFormCLS.idJefe);
                sucursal.ObjetivoVentas = oSucursalFormCLS.ObjetivoVentas;
                sucursal.VentasReales = oSucursalFormCLS.VentasReales;
            }
        }
        public void guardarSucursal(SucursalFormCLS oSucursalFormCLS)
        {
            int codSucursal = lista.Select(p => p.CodigoSucursal).Max() +1;
            lista.Add(new SucursalListCLS
            {
                CodigoSucursal = codSucursal,
                nombreCiudad = ciudadService.obtenerNombreCiudad(oSucursalFormCLS.idCiudad),
                Region = oSucursalFormCLS.Region,
                nombreJefe = jefeService.obtenerNombreJefe(oSucursalFormCLS.idJefe),
                ObjetivoVentas = oSucursalFormCLS.ObjetivoVentas,
                VentasReales = oSucursalFormCLS.VentasReales
            });

        }
        
        public List<SucursalListCLS> filtrarSucursal (string region)
        {
            List<SucursalListCLS> l = listaSucursal();
            if(region == "")
            {
                return l;
            }
            else
            {
                List<SucursalListCLS> listaFiltrada = l.Where(p => p.Region.ToUpper().Contains(region.ToUpper())).ToList();
                return listaFiltrada;
            }
        }
        public event Func<string, Task> OnSearch = delegate { return Task.CompletedTask; };

        public async Task notificarBusqueda(string region)
        {
            if(OnSearch != null)
            {
                await OnSearch.Invoke(region);  
            }
        }
    } 
}
