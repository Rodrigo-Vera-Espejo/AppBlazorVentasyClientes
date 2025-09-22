using Blazor.Entities.ClientesCLS;

namespace Form.Ventas.Services.ServicesCliente
{
    public class ClienteService
    {
        private List<ClienteCLS> lista;
        private RepresentanteService representantesServise;

        public ClienteService(RepresentanteService _representantesServise)
        {
            representantesServise = _representantesServise;
            lista = new List<ClienteCLS>();
            lista.Add(new ClienteCLS { CodigoCliente = 1, NombreCliente = "Cliente A", NombreRepresentante = "Rodrigo",LimiteCreditos = 120 });
            lista.Add(new ClienteCLS { CodigoCliente = 2, NombreCliente = "Cliente B", NombreRepresentante = "Boris", LimiteCreditos = 100 });
        }

        public List<ClienteCLS> listarClientes()
        {
            return lista;
        }

        public void eliminarCliente(int codigoCliente)
        {
            var listaQueda = lista.Where(p => p.CodigoCliente != codigoCliente).ToList();
            lista = listaQueda;
        }

        public ClienteFormCLS recuperarCliente(int codigoCliente)
        {
            var obj = lista.Where(p => p.CodigoCliente == codigoCliente).FirstOrDefault();
            if (obj != null)
            {
                return new ClienteFormCLS
                {
                    CodigoCliente = obj.CodigoCliente,
                    NombreCliente = obj.NombreCliente,
                    LimiteCreditos = obj.LimiteCreditos,
                    idRepresentante = representantesServise.obtenerIDRepresentante(obj.NombreRepresentante)
                };
            }
            else
            {
                return new ClienteFormCLS();
            }
        }
        public void editarCliente(ClienteFormCLS oClienteFormCLS)
        {
            var cliente = lista.FirstOrDefault(p => p.CodigoCliente == oClienteFormCLS.CodigoCliente);
            if (cliente != null)
            {
                cliente.NombreCliente = oClienteFormCLS.NombreCliente;
                cliente.LimiteCreditos = oClienteFormCLS.LimiteCreditos;
                cliente.NombreRepresentante = representantesServise.obtenerNombreRepresentante(oClienteFormCLS.idRepresentante);
            }
        }
        public void guardarCliente(ClienteFormCLS oClienteFormCLS)
        {
            int codigoClienteMaximo = lista.Select(p =>p.CodigoCliente).Max() +1;
            lista.Add(new ClienteCLS
            {
                CodigoCliente = codigoClienteMaximo,
                NombreCliente = oClienteFormCLS.NombreCliente,
                LimiteCreditos = oClienteFormCLS.LimiteCreditos,
                NombreRepresentante = representantesServise.obtenerNombreRepresentante(oClienteFormCLS.idRepresentante)
            });
        }

        public List<ClienteCLS> filtrarClientes(string nombreCliente)
        {
            List<ClienteCLS> l = listarClientes();
            if(nombreCliente == "")
            {
                return l;
            }
            else
            {
                List<ClienteCLS> listaFiltrada = l.Where(p => p.NombreCliente.ToUpper().Contains(nombreCliente.ToUpper())).ToList();
                return listaFiltrada;
            }
        }

        public event Func<string, Task> OnSearch = delegate { return Task.CompletedTask; };
        public async Task notificarBusqueda(string searchTerm)
        {
            if (OnSearch != null)
            {
                await OnSearch.Invoke(searchTerm);
            }
        }
    }
}
