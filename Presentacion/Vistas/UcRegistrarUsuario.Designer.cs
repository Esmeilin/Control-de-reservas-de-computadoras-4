namespace Control_de_reservas_de_computadoras_4
{
    partial class UcRegistrarUsuario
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            btnAceptar = new Button();
            lblLista = new Label();
            colId = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colCorreo = new DataGridViewTextBoxColumn();
            dgvUsuarios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Registrar usuario";
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 10F);
            lblId.Location = new Point(20, 70);
            lblId.Name = "lblId";
            lblId.Text = "ID del usuario";
            txtId.Font = new Font("Segoe UI", 10F);
            txtId.Location = new Point(20, 92);
            txtId.Name = "txtId";
            txtId.Size = new Size(250, 25);
            txtId.TabIndex = 0;
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(20, 132);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre";
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(20, 154);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 25);
            txtNombre.TabIndex = 1;
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 10F);
            lblCorreo.Location = new Point(20, 194);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Text = "Correo";
            txtCorreo.Font = new Font("Segoe UI", 10F);
            txtCorreo.Location = new Point(20, 216);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(250, 25);
            txtCorreo.TabIndex = 2;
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
            lblLista.Text = "Usuarios registrados";
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.ReadOnly = true;
            colCorreo.HeaderText = "Correo";
            colCorreo.Name = "colCorreo";
            colCorreo.ReadOnly = true;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[] { colId, colNombre, colCorreo });
            dgvUsuarios.Location = new Point(300, 92);
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.RowHeadersVisible = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(440, 428);
            dgvUsuarios.TabIndex = 4;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Name = "UcRegistrarUsuario";
            Size = new Size(760, 540);
            Controls.Add(lblTitulo);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(btnAceptar);
            Controls.Add(lblLista);
            Controls.Add(dgvUsuarios);
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Label lblId;
        private TextBox txtId;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private Button btnAceptar;
        private Label lblLista;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCorreo;
        private DataGridView dgvUsuarios;
    }
}
