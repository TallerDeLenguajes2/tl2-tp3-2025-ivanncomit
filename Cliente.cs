namespace ClienteEspacio
{
    public class Cliente
    {
        private string nombre;
        private string direccion;
        private int telefono;
        private string datosReferenciaDireccion;

        public Cliente(string nombre, string direccion, int telefono, string referencia)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.datosReferenciaDireccion = referencia;
        }

        public string ObtenerDireccion()
        {
            return direccion;
        }

        public string ObtenerNombre()
        {
            return nombre;
        }
        public int ObtenerTelefono()
        {
            return telefono;
        }
        public string ObtenerDatosReferencia()
        {
            return datosReferenciaDireccion;
        }
    }
}