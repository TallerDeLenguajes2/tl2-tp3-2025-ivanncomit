using CadeteEspacio;
using CadeteriaEspacio;
using PedidosEspacio;
using ClienteEspacio;
using AccesoDatosEspacio;

IAccesoADatos accesoADatos = SeleccionarTipoArchivo();
        
if (accesoADatos == null)   
{
    Console.WriteLine("No se seleccionó un tipo válido. Saliendo...");
    return;
}    

Cadeteria NuevaCadeteria = accesoADatos.CargarDatosCadeteria();
List<Cadete> cadetesCargados = accesoADatos.CargarDatosCadetes();

foreach (var cadete in cadetesCargados)
{
    NuevaCadeteria.AgregarCadete(cadete);
}

EjecutarAplicacion(NuevaCadeteria);

System.Console.WriteLine(NuevaCadeteria.GenerarInforme());;

IAccesoADatos SeleccionarTipoArchivo()
    {
        Console.WriteLine("Seleccione el tipo de archivo para cargar datos:");
        Console.WriteLine("1 - CSV");
        Console.WriteLine("2 - JSON");
        Console.Write("Opción: ");
        
        string opcion = Console.ReadLine();
        
        return opcion switch
        {
            "1" => new AccesoADatosCSV(),
            "2" => new AccesoADatosJSON(),
            _ => null
        };
    }

void EjecutarAplicacion(Cadeteria cadeteria)
{
    int opcionInterfaz=1, cantPedidos=0, telefonotemp;
    string obstemp, direcciontemp, nombretemp, datosreferenciatemp; 
    while(opcionInterfaz==1||opcionInterfaz==2||opcionInterfaz==3||opcionInterfaz==4)
    {
        MostrarInterfazOpciones();
        opcionInterfaz = int.Parse(Console.ReadLine());
        switch (opcionInterfaz)
        {
            case 1: //dar de alta pedido
                cantPedidos++;
                System.Console.Write("Cual es el pedido? ");
                obstemp = Console.ReadLine();
                System.Console.Write("A que direccion se entrega? ");
                direcciontemp = Console.ReadLine();
                System.Console.Write("A nombre de quien se realiza el pedido? ");
                nombretemp = Console.ReadLine();
                System.Console.Write("Nro de telefono de contacto: ");
                telefonotemp = int.Parse(Console.ReadLine());
                System.Console.Write("Algun dato de de referencia: ");
                datosreferenciatemp = Console.ReadLine();

                Pedido pedidotemp = new Pedido(cantPedidos, obstemp, new Cliente (nombretemp,direcciontemp,telefonotemp,datosreferenciatemp));
                NuevaCadeteria.AgregarPedido(pedidotemp);

                System.Console.WriteLine("----Pedido dado de alta----\n\n");
                
            break;
            case 2:
                List<Pedido> PedidosnoAsignados = NuevaCadeteria.ObtenerPedidosNoAsignados();
                System.Console.WriteLine("Pedidos sin asignar:");
                if(PedidosnoAsignados.Count>0)
                {
                    foreach(var pedido in PedidosnoAsignados)
                    {
                        System.Console.WriteLine($"\nNro: {pedido.ObtenerNro()} - {pedido.Obs()}");
                        pedido.VerDatosCliente();
                    }
                    System.Console.Write("\nIngrese el NRO del pedido a asignar: ");
                    int nroPedido = int.Parse(Console.ReadLine());
                    
                    System.Console.Write("Seleccione el cadete:\n");
                    foreach(var cadete in NuevaCadeteria.ObtenerListadoCadetes())
                    {
                        cadete.InfoCadete();
                    }
                    
                    System.Console.Write("Ingrese el ID del cadete: ");
                    int idCadete = int.Parse(Console.ReadLine());
                    
                    if (NuevaCadeteria.AsignarCadeteAPedido(idCadete, nroPedido))
                    {
                        System.Console.WriteLine("¡Pedido asignado correctamente!");
                    }
                    else
                    {
                        System.Console.WriteLine("Error al asignar pedido. Verifique los IDs.");
                    }
                }
                else
                {
                    System.Console.WriteLine("No hay pedidos sin asignar.");
                }
            break;
                
            case 3: //cambiarlos de estado
                System.Console.WriteLine("Seleccione un cadete para ver sus pedidos: ");
                int cadeteindice = 0;
                foreach(var cadete in NuevaCadeteria.ObtenerListadoCadetes())
                {
                    System.Console.Write($"[{cadeteindice}] - ");
                    System.Console.WriteLine(cadete.InfoCadete());;
                    cadeteindice++;
                }
                
                System.Console.WriteLine("Seleccione el cadete: ");
                int cadeteSeleccionadoindice = int.Parse(Console.ReadLine());
                
                if (cadeteSeleccionadoindice >= 0 && cadeteSeleccionadoindice < NuevaCadeteria.ObtenerListadoCadetes().Count)
                {
                    Cadete cadeteSeleccionado = NuevaCadeteria.ObtenerListadoCadetes()[cadeteSeleccionadoindice];
                    var pedidosCadete = NuevaCadeteria.ObtenerPedidosDeCadete(cadeteSeleccionado.ObtenerID());
                    
                    if (pedidosCadete.Count > 0)
                    {
                        System.Console.WriteLine("Pedidos del cadete:");
                        int pedidoindice = 0;
                        foreach(var pedido in pedidosCadete)
                        {
                            string estado = pedido.EstadoPedido() ? "ENTREGADO" : "PENDIENTE";
                            System.Console.WriteLine($"[{pedidoindice}] - {pedido.Obs()} - Estado: {estado}");
                            pedido.VerDatosCliente();
                            pedidoindice++;
                        }
                        
                        System.Console.WriteLine("Seleccione el pedido a cambiar de estado: ");
                        int pedidoSeleccionadoIndice = int.Parse(Console.ReadLine());
                        
                        if (pedidoSeleccionadoIndice >= 0 && pedidoSeleccionadoIndice < pedidosCadete.Count)
                        {
                            pedidosCadete[pedidoSeleccionadoIndice].MarcarEntregado();
                            System.Console.WriteLine("¡Pedido marcado como ENTREGADO!");
                        }
                        else
                        {
                            System.Console.WriteLine("Selección inválida.");
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("Este cadete no tiene pedidos asignados.");
                    }
                }
                else
                {
                    System.Console.WriteLine("Selección inválida.");
                }
            break;
            case 4: //reasignar pedido a otro cadete
                System.Console.WriteLine("Reasignar pedido entre cadetes:");
            
                var todosPedidosAsignados = NuevaCadeteria.ObtenerListadoPedidos().Where(p => p.TieneCadeteAsignado()).ToList();
            
                if (todosPedidosAsignados.Count > 0)
                {
                    System.Console.WriteLine("\nPedidos asignados:");
                    int pedidoIndice = 0;
                    foreach(var pedido in todosPedidosAsignados)
                    {
                        string estado = pedido.EstadoPedido() ? "ENTREGADO" : "PENDIENTE";
                        string cadeteAsignado = pedido.ObtenerCadeteAsignado().ObtenerNombre();
                        System.Console.WriteLine($"[{pedidoIndice}] - Nro: {pedido.ObtenerNro()} - {pedido.Obs()}");
                        System.Console.WriteLine($"     Estado: {estado} | Cadete: {cadeteAsignado}");
                        pedidoIndice++;
                    }
                    
                    System.Console.WriteLine("\nSeleccione el pedido a reasignar: ");
                    int pedidoSeleccionadoIndice = int.Parse(Console.ReadLine());
                    
                    if (pedidoSeleccionadoIndice >= 0 && pedidoSeleccionadoIndice < todosPedidosAsignados.Count)
                    {
                        Pedido pedidoAReasignar = todosPedidosAsignados[pedidoSeleccionadoIndice];
                        int nroPedido = pedidoAReasignar.ObtenerNro();
                        
                        System.Console.WriteLine("\nSeleccione el nuevo cadete:");
                        int cadeteIndice = 0;
                        foreach(var cadete in NuevaCadeteria.ObtenerListadoCadetes())
                        {
                            System.Console.Write($"[{cadeteIndice}] - ");
                            cadete.InfoCadete();
                            cadeteIndice++;
                        }
                        
                        System.Console.WriteLine("Seleccione el cadete DESTINO: ");
                        int cadeteDestinoIndice = int.Parse(Console.ReadLine());
                        
                        if (cadeteDestinoIndice >= 0 && cadeteDestinoIndice < NuevaCadeteria.ObtenerListadoCadetes().Count)
                        {
                            Cadete cadeteDestino = NuevaCadeteria.ObtenerListadoCadetes()[cadeteDestinoIndice];
                            
                            // Usar el nuevo método de reasignación
                            if (NuevaCadeteria.ReasignarPedido(nroPedido, cadeteDestino.ObtenerID()))
                            {
                                System.Console.WriteLine("¡Pedido reasignado correctamente!");
                            }
                            else
                            {
                                System.Console.WriteLine("Error al reasignar el pedido.");
                            }
                        }
                        else
                        {
                            System.Console.WriteLine("Selección de cadete inválida.");
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("Selección de pedido inválida.");
                    }
                }
                else
                {
                System.Console.WriteLine("No hay pedidos asignados para reasignar.");
                }
            break;
        }
    }
}


void MostrarInterfazOpciones()
{
    System.Console.WriteLine("\n\nOpcion 1 - Dar de alta pedido\n");
    System.Console.WriteLine("Opcion 2 - Asignar pedido a cadetes\n");
    System.Console.WriteLine("Opcion 3 - Cambiar de estado un pedido\n");
    System.Console.WriteLine("Opcion 4 - Reasignar algun pedido a otro cadete\n");
    System.Console.WriteLine("c/o - SALIR:  ");
}