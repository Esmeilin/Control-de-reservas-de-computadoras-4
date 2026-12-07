using Datos;

namespace Negocio
{
    public class ServicioReservas
    {
        public List<Reserva> ObtenerTodas()
        {
            using ReservasContext db = new ReservasContext();
            return new RepositorioReservas(db).ObtenerTodas();
        }

        public Resultado Reservar(int usuarioId, int computadoraId)
        {
            using ReservasContext db = new ReservasContext();
            RepositorioUsuarios usuarios = new RepositorioUsuarios(db);
            RepositorioComputadoras computadoras = new RepositorioComputadoras(db);
            RepositorioReservas reservas = new RepositorioReservas(db);

            Usuario? usuario = usuarios.BuscarPorId(usuarioId);
            Computadora? computadora = computadoras.BuscarPorId(computadoraId);

            if (usuario == null || computadora == null)
            {
                return Resultado.Error("Error: El usuario o la computadora no existen");
            }

            if (!computadora.Reservar())
            {
                return Resultado.Error("Error: La computadora no está disponible");
            }

            Reserva reserva = new Reserva(usuario, computadora);
            reservas.Agregar(reserva);
            reservas.Guardar();

            return Resultado.Correcto($"Reserva realizada correctamente\nNúmero de reserva: {reserva.Id}");
        }

        public Resultado Cancelar(int reservaId)
        {
            using ReservasContext db = new ReservasContext();
            RepositorioReservas reservas = new RepositorioReservas(db);

            Reserva? encontrada = reservas.BuscarPorId(reservaId);

            if (encontrada == null)
            {
                return Resultado.Error("Error: La reserva no existe");
            }

            encontrada.Computadora.Liberar();
            reservas.Eliminar(encontrada);
            reservas.Guardar();

            return Resultado.Correcto("Reserva cancelada correctamente");
        }
    }
}
