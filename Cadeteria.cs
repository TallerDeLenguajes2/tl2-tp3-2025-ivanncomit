using CadeteEspacio;
using PedidosEspacio;

namespace CadeteriaEspacio
{
    public class Cadeteria
    {
        private string nombre;
        private string telefono;
        private List<Cadete> listadoCadetes;
        private List<Pedido> listadoPedidos;


        public Cadeteria(string nombre, string telefono)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.listadoCadetes= new List<Cadete>();
            this.listadoPedidos = new List<Pedido>();
        }

        public void AniadirCadetes(string datos)
        {
            Cadete NuevoCadete = new Cadete(datos);
            listadoCadetes.Add(NuevoCadete);
        }

        public void AgregarCadete(Cadete cadete)
        {
            listadoCadetes.Add(cadete);
        }

        public void AgregarPedido(Pedido pedido)
        {
            listadoPedidos.Add(pedido);
        }

        public string ObtenerNombre()
        {
            return nombre;
        }

        public List<Cadete> ObtenerListadoCadetes()
        {
            return listadoCadetes;
        }

        public List<Pedido> ObtenerListadoPedidos()
        {
            return listadoPedidos;
        }

        public List<Pedido> ObtenerPedidosNoAsignados()
        {
            return listadoPedidos.Where(p => !p.TieneCadeteAsignado()).ToList();
        }

        // Nuevo método: JornalACobrar que recibe id del cadete
        public float JornalACobrar(int idCadete)
        {
            float dinero = 0;
            // Buscar pedidos asignados a este cadete y entregados
            foreach (var pedido in listadoPedidos)
            {
                if (pedido.TieneCadeteAsignado() && 
                    pedido.ObtenerCadeteAsignado().ObtenerID() == idCadete && 
                    pedido.EstadoPedido())
                {
                    dinero += 500;
                }
            }
            return dinero;
        }


        public bool AsignarCadeteAPedido(int idCadete, int idPedido)
        {
            // Buscar el cadete
            Cadete cadete = listadoCadetes.FirstOrDefault(c => c.ObtenerID() == idCadete);
            // Buscar el pedido
            Pedido pedido = listadoPedidos.FirstOrDefault(p => p.ObtenerNro() == idPedido);
            
            if (cadete != null && pedido != null)
            {
                pedido.AsignarCadete(cadete);
                return true;
            }
            return false;
        }

        public bool ReasignarPedido(int idPedido, int idNuevoCadete)
        {
            Pedido pedido = listadoPedidos.FirstOrDefault(p => p.ObtenerNro() == idPedido);
            Cadete nuevoCadete = listadoCadetes.FirstOrDefault(c => c.ObtenerID() == idNuevoCadete);
            
            if (pedido != null && nuevoCadete != null)
            {
                pedido.AsignarCadete(nuevoCadete);
                return true;
            }
            return false;
        }

        public List<Pedido> ObtenerPedidosDeCadete(int idCadete)
        {
            return listadoPedidos.Where(p => p.TieneCadeteAsignado() && 
                                           p.ObtenerCadeteAsignado().ObtenerID() == idCadete).ToList();
        }


        public string GenerarInforme()
        {
            var informe = new System.Text.StringBuilder();
            
            informe.AppendLine($"\n=== INFORME FINAL DE LA JORNADA ===");
            informe.AppendLine($"Cadetería: {nombre}");
            informe.AppendLine($"=====================================");
            
            float totalGeneral = 0;
            int totalEnvios = 0;
            
            foreach (var cadete in listadoCadetes)
            {
                float jornalCadete = JornalACobrar(cadete.ObtenerID());
                var pedidosDelCadete = ObtenerPedidosDeCadete(cadete.ObtenerID());
                int enviosCadete = pedidosDelCadete.Count(p => p.EstadoPedido());
                int pedidosAsignados = pedidosDelCadete.Count;
                
                informe.AppendLine($"\nCadete: {cadete.ObtenerNombre()} (ID: {cadete.ObtenerID()})");
                informe.AppendLine($"  - Pedidos asignados: {pedidosAsignados}");
                informe.AppendLine($"  - Envíos realizados: {enviosCadete}");
                informe.AppendLine($"  - Jornal a cobrar: ${jornalCadete}");
                
                totalGeneral += jornalCadete;
                totalEnvios += enviosCadete;
            }
            
            informe.AppendLine($"\n=====================================");
            informe.AppendLine($"TOTAL GENERAL:");
            informe.AppendLine($"  - Total envíos: {totalEnvios}");
            informe.AppendLine($"  - Monto total: ${totalGeneral}");
            informe.AppendLine($"  - Pedidos sin asignar: {ObtenerPedidosNoAsignados().Count}");
            
            if (listadoCadetes.Count > 0)
            {
                double promedioEnvios = (double)totalEnvios / listadoCadetes.Count;
                informe.AppendLine($"  - Promedio de envíos por cadete: {promedioEnvios:F2}");
            }
            
            informe.AppendLine($"=====================================\n");
            
            return informe.ToString();
        }
        
    }

}