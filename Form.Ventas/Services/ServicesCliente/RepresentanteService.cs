namespace Form.Ventas.Services.ServicesCliente
{
    public class RepresentanteService
    {
        private List<RepresentanteCLS> lista;
        public RepresentanteService()
        {
            lista = new List<RepresentanteCLS>();
            lista.Add(new RepresentanteCLS() { idRepresentante = 1, nombreRepresentante = "Rodrigo" });
            lista.Add(new RepresentanteCLS() { idRepresentante = 2, nombreRepresentante = "Boris" });
            lista.Add(new RepresentanteCLS() { idRepresentante = 3, nombreRepresentante = "Yostin" });
            lista.Add(new RepresentanteCLS() { idRepresentante = 4, nombreRepresentante = "Juan" });
        }
        public List<RepresentanteCLS> listarRepresentantes()
        {
            return lista;
        }
        public int obtenerIDRepresentante(string nombreRepresentante)
        {
            var obj = lista.Where(p => p.nombreRepresentante == nombreRepresentante).FirstOrDefault();
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return obj.idRepresentante;
            }
        }
        public string obtenerNombreRepresentante(int idRepresentante)
        {
            var obj = lista.Where(p => p.idRepresentante == idRepresentante).FirstOrDefault();
            if (obj == null)
            {
                return "";
            }
            else
            {
                return obj.nombreRepresentante;
            }
        }
    }
}
