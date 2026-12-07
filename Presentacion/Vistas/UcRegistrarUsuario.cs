using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class UcRegistrarUsuario : UserControl
    {
        private readonly ServicioUsuarios servicio = new ServicioUsuarios();

        public UcRegistrarUsuario()
        {
            InitializeComponent();
            CargarLista();
        }

        private void CargarLista()
        {
            try
            {
                dgvUsuarios.Rows.Clear();
                foreach (Usuario u in servicio.ObtenerTodos())
                {
                    dgvUsuarios.Rows.Add(u.Id, u.Nombre, u.Correo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}");
            }
        }

        private void btnAceptar_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int idUsuario))
            {
                MessageBox.Show("Error: Debes ingresar un dato válido");
                return;
            }

            try
            {
                Resultado resultado = servicio.Registrar(idUsuario, txtNombre.Text, txtCorreo.Text);
                MessageBox.Show(resultado.Mensaje);

                if (resultado.Exito)
                {
                    txtId.Clear();
                    txtNombre.Clear();
                    txtCorreo.Clear();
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
