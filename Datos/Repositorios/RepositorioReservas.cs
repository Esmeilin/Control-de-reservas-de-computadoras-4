using Microsoft.EntityFrameworkCore;

namespace Datos
{
    public class RepositorioReservas
    {
        private readonly ReservasContext db;

        public RepositorioReservas(ReservasContext db)
        {
            this.db = db;
        }

        public List<Reserva> ObtenerTodas()
        {
            return db.Reservas
                .AsNoTracking()
                .Include(r => r.Usuario)
                .Include(r => r.Computadora)
                .OrderBy(r => r.Id)
                .ToList();
        }

        public Reserva? BuscarPorId(int id)
        {
            return db.Reservas
                .Include(r => r.Computadora)
                .FirstOrDefault(r => r.Id == id);
        }

        public void Agregar(Reserva reserva)
        {
            db.Reservas.Add(reserva);
        }

        public void Eliminar(Reserva reserva)
        {
            db.Reservas.Remove(reserva);
        }

        public void Guardar()
        {
            db.SaveChanges();
        }
    }
}
