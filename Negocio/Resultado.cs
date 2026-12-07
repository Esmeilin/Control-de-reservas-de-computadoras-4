namespace Negocio
{
    public class Resultado
    {
        public bool Exito { get; }
        public string Mensaje { get; }

        private Resultado(bool exito, string mensaje)
        {
            Exito = exito;
            Mensaje = mensaje;
        }

        public static Resultado Correcto(string mensaje)
        {
            return new Resultado(true, mensaje);
        }

        public static Resultado Error(string mensaje)
        {
            return new Resultado(false, mensaje);
        }
    }
}
