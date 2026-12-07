namespace Control_de_reservas_de_computadoras_4
{
    partial class UcReservar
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
            lblUsuario = new Label();
            cmbUsuario = new ComboBox();
            lblComputadora = new Label();
            cmbComputadora = new ComboBox();
            btnAceptar = new Button();
            lblLista = new Label();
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
            lblTitulo.Text = "Reservar computadora";
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10F);
            lblUsuario.Location = new Point(20, 70);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Text = "Usuario";
            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsuario.Font = new Font("Segoe UI", 10F);
            cmbUsuario.Location = new Point(20, 92);
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(250, 25);
            cmbUsuario.TabIndex = 0;
            lblComputadora.AutoSize = true;
            lblComputadora.Font = new Font("Segoe UI", 10F);
            lblComputadora.Location = new Point(20, 132);
            lblComputadora.Name = "lblComputadora";
            lblComputadora.Text = "Computadora disponible";
            cmbComputadora.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbComputadora.Font = new Font("Segoe UI", 10F);
            cmbComputadora.Location = new Point(20, 154);
            cmbComputadora.Name = "cmbComputadora";
            cmbComputadora.Size = new Size(250, 25);
            cmbComputadora.TabIndex = 1;
            btnAceptar.BackColor = Color.FromArgb(0, 120, 215);
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10F);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(20, 202);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(250, 35);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Reservar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            lblLista.AutoSize = true;
            lblLista.Font = new Font("Segoe UI", 10F);
            lblLista.Location = new Point(300, 70);
            lblLista.Name = "lblLista";
            lblLista.Text = "Computadoras";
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
            dgvComputadoras.Location = new Point(300, 92);
            dgvComputadoras.MultiSelect = false;
            dgvComputadoras.Name = "dgvComputadoras";
            dgvComputadoras.ReadOnly = true;
            dgvComputadoras.RowHeadersVisible = false;
            dgvComputadoras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComputadoras.Size = new Size(440, 428);
            dgvComputadoras.TabIndex = 3;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "UcReservar";
            Size = new Size(760, 540);
            Controls.Add(lblTitulo);
            Controls.Add(lblUsuario);
            Controls.Add(cmbUsuario);
            Controls.Add(lblComputadora);
            Controls.Add(cmbComputadora);
            Controls.Add(btnAceptar);
            Controls.Add(lblLista);
            Controls.Add(dgvComputadoras);
            ((System.ComponentModel.ISupportInitialize)dgvComputadoras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblUsuario;
        private ComboBox cmbUsuario;
        private Label lblComputadora;
        private ComboBox cmbComputadora;
        private Button btnAceptar;
        private Label lblLista;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colModelo;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridView dgvComputadoras;
    }
}
