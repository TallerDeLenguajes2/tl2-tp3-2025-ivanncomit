using CadeteEspacio;
using CadeteriaEspacio;

namespace AccesoDatosEspacio
{
    public interface IAccesoADatos
    {
        Cadeteria CargarDatosCadeteria();
        List<Cadete> CargarDatosCadetes();
    }
}