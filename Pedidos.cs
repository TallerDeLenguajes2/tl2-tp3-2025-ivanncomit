using ClienteEspacio;
using CadeteEspacio;

namespace PedidosEspacio
{
    public class Pedido
    {
        private int nro;
        private string obs;
        private Cliente cliente;
        private bool estado;
        private Cadete cadeteAsignado;

        public Pedido(int nro, string obs, Cliente cliente)
        {
            this.nro = nro;
            this.obs = obs;
            this.cliente = cliente;
            this.estado = false;
            this.cadeteAsignado = null;
        }

        public void AsignarCadete(Cadete cadete)
        {
            this.cadeteAsignado = cadete;
        }

        public void QuitarCadete()
        {
            this.cadeteAsignado = null;
        }

        public Cadete ObtenerCadeteAsignado()
        {
            return cadeteAsignado;
        }

        public bool TieneCadeteAsignado()
        {
            return cadeteAsignado != null;
        }

        public int ObtenerNro()
        {
            return nro;
        }

        public string Obs()
        {
            return obs;
        }
        public void VerDireccionCliente()
        {
            System.Console.WriteLine("La direccion del Cliente es: " + cliente.ObtenerDireccion());;
        }
        public void VerDatosCliente()
        {
            System.Console.WriteLine("Nombre: " + cliente.ObtenerNombre() + "| Direccion: " + cliente.ObtenerDireccion() + "| Telefono: " + cliente.ObtenerTelefono()+ "| Datos de referencia para entrega: " + cliente.ObtenerDatosReferencia());;
        }

        public bool EstadoPedido()
        {
            return estado;
        }
        
        public void MarcarEntregado()
        {
            estado = true;
        }
    }
}