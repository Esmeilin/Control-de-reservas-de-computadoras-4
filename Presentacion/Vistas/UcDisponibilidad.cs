using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class UcDisponibilidad : UserControl
    {
        private readonly ServicioComputadoras servicio = new ServicioComputadoras();

        public UcDisponibilidad()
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
                    lblResumen.Text = "No hay computadoras registradas";
                    return;
                }

                int disponibles = lista.Count(c => c.Disponible);
                lblResumen.Text = $"Total: {lista.Count}    Disponibles: {disponibles}    Reservadas: {lista.Count - disponibles}";

                foreach (Computadora c in lista)
                {
                    dgvComputadoras.Rows.Add(c.Id, c.Marca, c.Modelo, c.Disponible ? "Disponible" : "Reservada");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }
    }
}
