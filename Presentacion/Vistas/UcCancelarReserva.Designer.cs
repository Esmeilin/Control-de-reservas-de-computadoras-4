namespace Control_de_reservas_de_computadoras_4
{
    partial class UcCancelarReserva
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblNumero = new Label();
            txtNumero = new TextBox();
            btnAceptar = new Button();
            lblLista = new Label();
            colId = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colComputadora = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            dgvReservas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Cancelar reserva";
            lblNumero.AutoSize = true;
            lblNumero.Font = new Font("Segoe UI", 10F);
            lblNumero.Location = new Point(20, 70);
            lblNumero.Name = "lblNumero";
            lblNumero.Text = "Número de reserva";
            txtNumero.Font = new Font("Segoe UI", 10F);
            txtNumero.Location = new Point(20, 92);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(250, 25);
            txtNumero.TabIndex = 0;
            btnAceptar.BackColor = Color.FromArgb(0, 120, 215);
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10F);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(20, 140);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(250, 35);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Cancelar reserva";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            lblLista.AutoSize = true;
            lblLista.Font = new Font("Segoe UI", 10F);
            lblLista.Location = new Point(300, 70);
            lblLista.Name = "lblLista";
            lblLista.Text = "Reservas (haz clic en una para seleccionarla)";
            colId.HeaderText = "Reserva";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colUsuario.HeaderText = "Usuario";
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            colComputadora.HeaderText = "Computadora";
            colComputadora.Name = "colComputadora";
            colComputadora.ReadOnly = true;
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Columns.AddRange(new DataGridViewColumn[] { colId, colUsuario, colComputadora, colFecha });
            dgvReservas.Location = new Point(300, 92);
            dgvReservas.MultiSelect = false;
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(440, 428);
            dgvReservas.TabIndex = 2;
            dgvReservas.CellClick += dgvReservas_CellClick;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "UcCancelarReserva";
            Size = new Size(760, 540);
            Controls.Add(lblTitulo);
            Controls.Add(lblNumero);
            Controls.Add(txtNumero);
            Controls.Add(btnAceptar);
            Controls.Add(lblLista);
            Controls.Add(dgvReservas);
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblNumero;
        private TextBox txtNumero;
        private Button btnAceptar;
        private Label lblLista;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colComputadora;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridView dgvReservas;
    }
}
