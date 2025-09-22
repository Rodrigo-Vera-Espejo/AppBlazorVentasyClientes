namespace Form.Ventas.Services
{
    public class JefeService
    {
        private List<JefesCLS> lista;
        public JefeService()
        {
            lista = new List<JefesCLS>();
            lista.Add(new JefesCLS() { idJefe = 1, nombreJefe = "Rodrigo" });
            lista.Add(new JefesCLS() { idJefe = 2, nombreJefe = "Boris" });
            lista.Add(new JefesCLS() { idJefe = 3, nombreJefe = "Yostin" });
            lista.Add(new JefesCLS() { idJefe = 4, nombreJefe = "Juan" });
        }
        public List<JefesCLS> listarJefes()
        {
            return lista;
        }

        public int obtenerIDJefe (string nombreJefe)
        {
            var obj = lista.Where(p => p.nombreJefe == nombreJefe).FirstOrDefault();
            if(obj == null)
            {
                return 0;
            }
            else
            {
                return obj.idJefe;
            }
        }

        public string obtenerNombreJefe(int idJefe)
        {
            var obj = lista.Where(p => p.idJefe == idJefe).FirstOrDefault();
            if (obj == null)
            {
                return "";
            }
            else
            {
                return obj.nombreJefe;
            }
        }
    }
}
