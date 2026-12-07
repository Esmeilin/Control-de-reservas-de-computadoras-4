using Datos;

namespace Negocio
{
    public class ServicioSistema
    {
        public void Iniciar()
        {
            BaseDatos.Crear();
        }
    }
}
