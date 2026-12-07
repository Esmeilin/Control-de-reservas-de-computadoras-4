using Datos;

namespace Negocio
{
    public class ServicioComputadoras
    {
        public List<Computadora> ObtenerTodas()
        {
            using ReservasContext db = new ReservasContext();
            return new RepositorioComputadoras(db).ObtenerTodas();
        }

        public List<Computadora> ObtenerDisponibles()
        {
            using ReservasContext db = new ReservasContext();
            return new RepositorioComputadoras(db).ObtenerDisponibles();
        }

        public Resultado Registrar(int id, string marca, string modelo)
        {
            marca = marca.Trim();
            modelo = modelo.Trim();

            if (id <= 0)
            {
                return Resultado.Error("Error: El ID debe ser mayor que cero");
            }

            if (marca == "" || modelo == "")
            {
                return Resultado.Error("Error: Debes ingresar la marca y el modelo");
            }

            using ReservasContext db = new ReservasContext();
            RepositorioComputadoras repositorio = new RepositorioComputadoras(db);

            if (repositorio.Existe(id))
            {
                return Resultado.Error("Error: Esta computadora ya existe");
            }

            repositorio.Agregar(new Computadora(id, marca, modelo));
            repositorio.Guardar();

            return Resultado.Correcto("Computadora registrada correctamente");
        }
    }
}
