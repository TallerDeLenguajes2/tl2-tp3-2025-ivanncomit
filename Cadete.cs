using PedidosEspacio;

namespace CadeteEspacio
{
    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private int telefono;

        public Cadete(string datos)
        {
            string [] datosseparados = datos.Split(";");
            this.id = int.Parse(datosseparados[0]);
            this.nombre = datosseparados[1];
            this.direccion = datosseparados[2];
            this.telefono = int.Parse(datosseparados[3]);
        }      


        public int ObtenerID()
        {
            return id;
        }

        public string ObtenerNombre()
        {
            return nombre;
        }
        public string ObtenerDireccion()
        {
            return direccion;
        }
        public int ObtenerTelefono()
        {
            return telefono;
        }
        public void InfoCadete()
        {
            System.Console.WriteLine($"Nombre: {ObtenerNombre()} | ID: {ObtenerID()} | Telefono: {ObtenerTelefono()}");
        }
    }
}