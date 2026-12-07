using Negocio;

namespace Control_de_reservas_de_computadoras_4
{
    public partial class FormPrincipal : Form
    {
        private readonly ServicioSistema servicioSistema = new ServicioSistema();

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object? sender, EventArgs e)
        {
            try
            {
                servicioSistema.Iniciar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con la base de datos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Seleccionar(int select)
        {
            switch (select)
            {
                case 1:
                    MostrarVista(btnRegistrarComputadora, new UcRegistrarComputadora());
                    break;
                case 2:
                    MostrarVista(btnRegistrarUsuario, new UcRegistrarUsuario());
                    break;
                case 3:
                    MostrarVista(btnReservar, new UcReservar());
                    break;
                case 4:
                    MostrarVista(btnDisponibilidad, new UcDisponibilidad());
                    break;
                case 5:
                    MostrarVista(btnCancelarReserva, new UcCancelarReserva());
                    break;
                case 6:
                    MostrarVista(btnMostrarReservas, new UcReservas());
                    break;
                case 7:
                    if (MessageBox.Show("¿Deseas salir del sistema?", "Salir",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        Close();
                    }
                    break;
            }
        }

        private void MostrarVista(Button boton, UserControl vista)
        {
            foreach (Control c in panelMenu.Controls)
            {
                if (c is Button b)
                {
                    b.BackColor = panelMenu.BackColor;
                }
            }
            boton.BackColor = Color.FromArgb(0, 120, 215);

            var anteriores = panelContenido.Controls.Cast<Control>().ToList();
            panelContenido.Controls.Clear();
            foreach (Control c in anteriores)
            {
                c.Dispose();
            }

            vista.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(vista);
        }

        private void btnRegistrarComputadora_Click(object? sender, EventArgs e) => Seleccionar(1);
        private void btnRegistrarUsuario_Click(object? sender, EventArgs e) => Seleccionar(2);
        private void btnReservar_Click(object? sender, EventArgs e) => Seleccionar(3);
        private void btnDisponibilidad_Click(object? sender, EventArgs e) => Seleccionar(4);
        private void btnCancelarReserva_Click(object? sender, EventArgs e) => Seleccionar(5);
        private void btnMostrarReservas_Click(object? sender, EventArgs e) => Seleccionar(6);
        private void btnSalir_Click(object? sender, EventArgs e) => Seleccionar(7);
    }
}
