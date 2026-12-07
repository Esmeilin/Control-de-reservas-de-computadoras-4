using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class UcCancelarReserva : UserControl
    {
        private readonly ServicioReservas servicio = new ServicioReservas();

        public UcCancelarReserva()
        {
            InitializeComponent();
            CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                dgvReservas.Rows.Clear();
                foreach (Reserva r in servicio.ObtenerTodas())
                {
                    dgvReservas.Rows.Add(r.Id, r.Usuario.Nombre,
                        $"{r.Computadora.Marca} {r.Computadora.Modelo}", r.Fecha.ToString("dd/MM/yyyy HH:mm"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }

        private void dgvReservas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNumero.Text = dgvReservas.Rows[e.RowIndex].Cells["colId"].Value?.ToString();
            }
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtNumero.Text, out int reservaId))
            {
                MessageBox.Show("Error: Debes ingresar un dato válido");
                return;
            }

            if (MessageBox.Show($"¿Deseas cancelar la reserva {reservaId}?", "Cancelar reserva",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Resultado resultado = servicio.Cancelar(reservaId);
                MessageBox.Show(resultado.Mensaje);

                if (resultado.Exito)
                {
                    txtNumero.Clear();
                    CargarLista();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }
    }
}
