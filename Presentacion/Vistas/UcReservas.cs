using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class UcReservas : UserControl
    {
        private readonly ServicioReservas servicio = new ServicioReservas();

        public UcReservas()
        {
            InitializeComponent();
            Cargar();
        }

        private void Cargar()
        {
            try
            {
                var lista = servicio.ObtenerTodas();

                if (lista.Count == 0)
                {
                    lblResumen.Text = "No hay reservas registradas";
                    return;
                }

                lblResumen.Text = $"Total de reservas: {lista.Count}";

                foreach (Reserva r in lista)
                {
                    dgvReservas.Rows.Add(r.Id, r.Usuario.Nombre, r.Computadora.Marca,
                        r.Computadora.Modelo, r.Fecha.ToString("dd/MM/yyyy HH:mm"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }
    }
}
