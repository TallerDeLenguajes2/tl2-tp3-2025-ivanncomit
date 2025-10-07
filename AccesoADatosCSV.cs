using System.Linq;
using CadeteEspacio;
using CadeteriaEspacio;

namespace AccesoDatosEspacio
{
    public class AccesoADatosCSV : IAccesoADatos
    {
        public Cadeteria CargarDatosCadeteria()
        {
            try
            {
                string archivoCadeteria = "cadeteria.csv";
                if (File.Exists(archivoCadeteria))
                {
                    string linea = File.ReadAllLines(archivoCadeteria).First();
                    string[] datos = linea.Split(";");
                    return new Cadeteria(datos[0], datos[1]);
                }
                return new Cadeteria("Cadeteria Predeterminada", "000000000");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando cadetería CSV: {ex.Message}");
                return new Cadeteria("Cadeteria Predeterminada", "000000000");
            }
        }

        public List<Cadete> CargarDatosCadetes()
        {
            List<Cadete> cadetes = new List<Cadete>();
            try
            {
                string archivoCadetes = "cadetes.csv";
                if (File.Exists(archivoCadetes))
                {
                    string[] lineas = File.ReadAllLines(archivoCadetes);
                    foreach (string linea in lineas)
                    {
                        cadetes.Add(new Cadete(linea));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando cadetes CSV: {ex.Message}");
            }
            return cadetes;
        }
    }
}