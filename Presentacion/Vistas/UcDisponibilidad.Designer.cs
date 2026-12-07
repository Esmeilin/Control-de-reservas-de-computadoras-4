namespace Control_de_reservas_de_computadoras_4
{
    partial class UcDisponibilidad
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
            colMarca = new DataGridViewTextBoxColumn();
            colModelo = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            dgvComputadoras = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvComputadoras).BeginInit();
            SuspendLayout();
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Consultar disponibilidad";
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI", 10F);
            lblResumen.Location = new Point(20, 55);
            lblResumen.Name = "lblResumen";
            lblResumen.Text = "";
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colMarca.HeaderText = "Marca";
            colMarca.Name = "colMarca";
            colMarca.ReadOnly = true;
            colModelo.HeaderText = "Modelo";
            colModelo.Name = "colModelo";
            colModelo.ReadOnly = true;
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            dgvComputadoras.AllowUserToAddRows = false;
            dgvComputadoras.AllowUserToDeleteRows = false;
            dgvComputadoras.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvComputadoras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComputadoras.BackgroundColor = Color.White;
            dgvComputadoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComputadoras.Columns.AddRange(new DataGridViewColumn[] { colId, colMarca, colModelo, colEstado });
            dgvComputadoras.Location = new Point(20, 85);
            dgvComputadoras.MultiSelect = false;
            dgvComputadoras.Name = "dgvComputadoras";
            dgvComputadoras.ReadOnly = true;
            dgvComputadoras.RowHeadersVisible = false;
            dgvComputadoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComputadoras.Size = new Size(720, 435);
            dgvComputadoras.TabIndex = 0;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "UcDisponibilidad";
            Size = new Size(760, 540);
            Controls.Add(lblTitulo);
            Controls.Add(lblResumen);
            Controls.Add(dgvComputadoras);
            ((System.ComponentModel.ISupportInitialize)dgvComputadoras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblResumen;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colModelo;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridView dgvComputadoras;
    }
}
