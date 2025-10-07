using System.Text.Json;
using CadeteEspacio;
using CadeteriaEspacio;

namespace AccesoDatosEspacio
{
    public class AccesoADatosJSON : IAccesoADatos
    {
        public Cadeteria CargarDatosCadeteria()
        {
            try
            {
                string archivoCadeteria = "cadeteria.json";
                if (File.Exists(archivoCadeteria))
                {
                    string json = File.ReadAllText(archivoCadeteria);
                    var datos = JsonSerializer.Deserialize<CadeteriaData>(json);
                    return new Cadeteria(datos.Nombre, datos.Telefono);
                }
                return new Cadeteria("Cadeteria Predeterminada", "000000000");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando cadetería JSON: {ex.Message}");
                return new Cadeteria("Cadeteria Predeterminada", "000000000");
            }
        }

        public List<Cadete> CargarDatosCadetes()
        {
            List<Cadete> cadetes = new List<Cadete>();
            try
            {
                string archivoCadetes = "cadetes.json";
                if (File.Exists(archivoCadetes))
                {
                    string json = File.ReadAllText(archivoCadetes);
                    var datosCadetes = JsonSerializer.Deserialize<List<CadeteData>>(json);
                    
                    foreach (var dato in datosCadetes)
                    {
                        string linea = $"{dato.Id};{dato.Nombre};{dato.Direccion};{dato.Telefono}";
                        cadetes.Add(new Cadete(linea));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error cargando cadetes JSON: {ex.Message}");
            }
            return cadetes;
        }

        // Clases auxiliares para deserialización
        private class CadeteriaData
        {
            public string Nombre { get; set; }
            public string Telefono { get; set; }
        }

        private class CadeteData
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Direccion { get; set; }
            public string Telefono { get; set; }
        }
    }
}