using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class UcRegistrarComputadora : UserControl
    {
        private readonly ServicioComputadoras servicio = new ServicioComputadoras();

        public UcRegistrarComputadora()
        {
            InitializeComponent();
            CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                dgvComputadoras.Rows.Clear();
                foreach (Computadora c in servicio.ObtenerTodas())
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
            if (!int.TryParse(txtId.Text, out int idComputadora))
            {
                MessageBox.Show("Error: Debes ingresar un dato válido");
                return;
            }

            try
            {
                Resultado resultado = servicio.Registrar(idComputadora, txtMarca.Text, txtModelo.Text);
                MessageBox.Show(resultado.Mensaje);

                if (resultado.Exito)
                {
                    txtId.Clear();
                    txtMarca.Clear();
                    txtModelo.Clear();
                    txtId.Focus();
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
