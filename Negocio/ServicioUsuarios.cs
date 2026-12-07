using Datos;

namespace Negocio
{
    public class ServicioUsuarios
    {
        public List<Usuario> ObtenerTodos()
        {
            using ReservasContext db = new ReservasContext();
            return new RepositorioUsuarios(db).ObtenerTodos();
        }

        public Resultado Registrar(int id, string nombre, string correo)
        {
            nombre = nombre.Trim();
            correo = correo.Trim();

            if (id <= 0)
            {
                return Resultado.Error("Error: El ID debe ser mayor que cero");
            }

            if (nombre == "" || correo == "")
            {
                return Resultado.Error("Error: Debes ingresar el nombre y el correo");
            }

            if (!correo.Contains('@') || !correo.Contains('.'))
            {
                return Resultado.Error("Error: El correo no es válido");
            }

            using ReservasContext db = new ReservasContext();
            RepositorioUsuarios repositorio = new RepositorioUsuarios(db);

            if (repositorio.Existe(id))
            {
                return Resultado.Error("Error: Este usuario ya existe");
            }

            repositorio.Agregar(new Usuario(id, nombre, correo));
            repositorio.Guardar();

            return Resultado.Correcto("Usuario registrado correctamente");
        }
    }
}
