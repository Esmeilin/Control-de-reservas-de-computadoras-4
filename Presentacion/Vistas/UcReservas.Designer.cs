namespace Control_de_reservas_de_computadoras_4
{
    partial class UcReservas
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
            lblResumen = new Label();
            colId = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colComputadora = new DataGridViewTextBoxColumn();
            colModelo = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            dgvReservas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Reservas registradas";
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 10F);
            lblResumen.Location = new Point(20, 55);
            lblResumen.Name = "lblResumen";
            lblResumen.Text = "";
            colId.HeaderText = "Reserva";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colUsuario.HeaderText = "Usuario";
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            colComputadora.HeaderText = "Computadora";
            colComputadora.Name = "colComputadora";
            colComputadora.ReadOnly = true;
            colModelo.HeaderText = "Modelo";
            colModelo.Name = "colModelo";
            colModelo.ReadOnly = true;
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            dgvReservas.AllowUserToAddRows = false;
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Columns.AddRange(new DataGridViewColumn[] { colId, colUsuario, colComputadora, colModelo, colFecha });
            dgvReservas.Location = new Point(20, 85);
            dgvReservas.MultiSelect = false;
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.RowHeadersVisible = false;
            dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservas.Size = new Size(720, 435);
            dgvReservas.TabIndex = 0;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "UcReservas";
            Size = new Size(760, 540);
            Controls.Add(lblTitulo);
            Controls.Add(lblResumen);
            Controls.Add(dgvReservas);
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblResumen;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colComputadora;
        private DataGridViewTextBoxColumn colModelo;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridView dgvReservas;
    }
}
