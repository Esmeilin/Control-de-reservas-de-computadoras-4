using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class UcReservar : UserControl
    {
        private readonly ServicioUsuarios servicioUsuarios = new ServicioUsuarios();
        private readonly ServicioComputadoras servicioComputadoras = new ServicioComputadoras();
        private readonly ServicioReservas servicioReservas = new ServicioReservas();

        public UcReservar()
        {
            InitializeComponent();
            Cargar();
        }

        private void Cargar()
        {
            try
            {
                cmbUsuario.DataSource = servicioUsuarios.ObtenerTodos()
                    .Select(u => new { u.Id, Texto = $"{u.Id} - {u.Nombre}" })
                    .ToList();
                cmbUsuario.DisplayMember = "Texto";
                cmbUsuario.ValueMember = "Id";

                cmbComputadora.DataSource = servicioComputadoras.ObtenerDisponibles()
                    .Select(c => new { c.Id, Texto = $"{c.Id} - {c.Marca} {c.Modelo}" })
                    .ToList();
                cmbComputadora.DisplayMember = "Texto";
                cmbComputadora.ValueMember = "Id";

                dgvComputadoras.Rows.Clear();
                foreach (Computadora c in servicioComputadoras.ObtenerTodas())
                {
                    dgvComputadoras.Rows.Add(c.Id, c.Marca, c.Modelo, c.Disponible ? "Disponible" : "Reservada");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            if (cmbUsuario.SelectedValue is not int usuarioId ||
                cmbComputadora.SelectedValue is not int computadoraId)
            {
                MessageBox.Show("Error: Debes seleccionar un usuario y una computadora");
                return;
            }

            try
            {
                Resultado resultado = servicioReservas.Reservar(usuarioId, computadoraId);
                MessageBox.Show(resultado.Mensaje);

                if (resultado.Exito)
                {
                    Cargar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }
    }
}
