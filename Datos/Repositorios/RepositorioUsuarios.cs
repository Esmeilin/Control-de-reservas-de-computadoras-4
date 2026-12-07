using Microsoft.EntityFrameworkCore;

namespace Datos
{
    public class RepositorioUsuarios
    {
        private readonly ReservasContext db;

        public RepositorioUsuarios(ReservasContext db)
        {
            this.db = db;
        }

        public List<Usuario> ObtenerTodos()
        {
            return db.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .ToList();
        }

        public Usuario? BuscarPorId(int id)
        {
            return db.Usuarios.Find(id);
        }

        public bool Existe(int id)
        {
            return db.Usuarios.Any(u => u.Id == id);
        }

        public void Agregar(Usuario usuario)
        {
            db.Usuarios.Add(usuario);
        }

        public void Guardar()
        {
            db.SaveChanges();
        }
    }
}
