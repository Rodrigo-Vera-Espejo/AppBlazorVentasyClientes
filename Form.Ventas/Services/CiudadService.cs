using Blazor.Entities;

namespace Form.Ventas.Services
{
    public class CiudadService
    {
        private List<CiudadesCLS> lista;
        public CiudadService()
        {
            lista = new List<CiudadesCLS> ();
            lista.Add(new CiudadesCLS() { idCiudad = 1, nombreCiudad = "La Paz" });
            lista.Add(new CiudadesCLS() { idCiudad = 2, nombreCiudad = "Oruro" });
            lista.Add(new CiudadesCLS() { idCiudad = 3, nombreCiudad = "Potosi" });
            lista.Add(new CiudadesCLS() { idCiudad = 4, nombreCiudad = "Pando" });
            lista.Add(new CiudadesCLS() { idCiudad = 5, nombreCiudad = "Beni" });
            lista.Add(new CiudadesCLS() { idCiudad = 6, nombreCiudad = "Santa Cruz" });
            lista.Add(new CiudadesCLS() { idCiudad = 7, nombreCiudad = "Tarija" });
            lista.Add(new CiudadesCLS() { idCiudad = 8, nombreCiudad = "Cochabamba" });
            lista.Add(new CiudadesCLS() { idCiudad = 9, nombreCiudad = "Sucre" });
        }

        public List<CiudadesCLS> listarCiudades()
        {
            return lista;
        }

        public int obtenerIDCiudad(string nombreCiudad)
        {
            var obj = lista.Where(p => p.nombreCiudad == nombreCiudad).FirstOrDefault();
            if (obj == null)
            {
                return 0;
            }
            else
            {
                return obj.idCiudad;
            }
        }
        public string obtenerNombreCiudad(int idCiudad)
        {
            var obj = lista.Where(p => p.idCiudad == idCiudad).FirstOrDefault();
            if (obj == null)
            {
                return "";
            }
            else
            {
                return obj.nombreCiudad;
            }
        }
    }
}
