using Microsoft.EntityFrameworkCore;

namespace Datos
{
    public class RepositorioComputadoras
    {
        private readonly ReservasContext db;

        public RepositorioComputadoras(ReservasContext db)
        {
            this.db = db;
        }

        public List<Computadora> ObtenerTodas()
        {
            return db.Computadoras
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToList();
        }

        public List<Computadora> ObtenerDisponibles()
        {
            return db.Computadoras
                .AsNoTracking()
                .Where(c => c.Disponible)
                .OrderBy(c => c.Id)
                .ToList();
        }

        public Computadora? BuscarPorId(int id)
        {
            return db.Computadoras.Find(id);
        }

        public bool Existe(int id)
        {
            return db.Computadoras.Any(c => c.Id == id);
        }

        public void Agregar(Computadora computadora)
        {
            db.Computadoras.Add(computadora);
        }

        public void Guardar()
        {
            db.SaveChanges();
        }
    }
}
