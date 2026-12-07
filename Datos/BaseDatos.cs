namespace Datos
{
    public static class BaseDatos
    {
        public static void Crear()
        {
            using ReservasContext db = new ReservasContext();
            db.Database.EnsureCreated();
        }
    }
}
