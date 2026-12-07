namespace Control_de_reservas_de_computadoras_4
{
    partial class UcRegistrarComputadora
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
            lblId = new Label();
            txtId = new TextBox();
            lblMarca = new Label();
            txtMarca = new TextBox();
            lblModelo = new Label();
            txtModelo = new TextBox();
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
            lblTitulo.Text = "Registrar computadora";
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 10F);
            lblId.Location = new Point(20, 70);
            lblId.Name = "lblId";
            lblId.Text = "ID de la computadora";
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(20, 92);
            txtId.Name = "txtId";
            txtId.Size = new Size(250, 25);
            txtId.TabIndex = 0;
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 10F);
            lblMarca.Location = new Point(20, 132);
            lblMarca.Name = "lblMarca";
            lblMarca.Text = "Marca";
            txtMarca.Font = new Font("Segoe UI", 10F);
            txtMarca.Location = new Point(20, 154);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(250, 25);
            txtMarca.TabIndex = 1;
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 10F);
            lblModelo.Location = new Point(20, 194);
            lblModelo.Name = "lblModelo";
            lblModelo.Text = "Modelo";
            txtModelo.Font = new Font("Segoe UI", 10F);
            txtModelo.Location = new Point(20, 216);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(250, 25);
            txtModelo.TabIndex = 2;
            btnAceptar.BackColor = Color.FromArgb(0, 120, 215);
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10F);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(20, 264);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(250, 35);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Registrar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            lblLista.AutoSize = true;
            lblLista.Font = new Font("Segoe UI", 10F);
            lblLista.Location = new Point(300, 70);
            lblLista.Name = "lblLista";
            lblLista.Text = "Computadoras registradas";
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
            dgvComputadoras.TabIndex = 4;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "UcRegistrarComputadora";
            Size = new Size(760, 540);
            Controls.Add(lblTitulo);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblMarca);
            Controls.Add(txtMarca);
            Controls.Add(lblModelo);
            Controls.Add(txtModelo);
            Controls.Add(btnAceptar);
            Controls.Add(lblLista);
            Controls.Add(dgvComputadoras);
            ((System.ComponentModel.ISupportInitialize)dgvComputadoras).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblId;
        private TextBox txtId;
        private Label lblMarca;
        private TextBox txtMarca;
        private Label lblModelo;
        private TextBox txtModelo;
        private Button btnAceptar;
        private Label lblLista;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colModelo;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridView dgvComputadoras;
    }
}
