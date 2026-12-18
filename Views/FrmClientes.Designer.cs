namespace Autolavado.Views
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblTelefono = new Label();
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre y apellido";

            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(290, 20);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono";

            txtNombre.Location = new Point(20, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 27);

            txtTelefono.Location = new Point(290, 42);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(200, 27);

            btnAgregar.Location = new Point(20, 90);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 35);
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;

            btnModificar.Location = new Point(130, 90);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(100, 35);
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;

            btnEliminar.Location = new Point(240, 90);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 35);
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;

            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.Location = new Point(20, 140);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(660, 320);
            dgvClientes.CellClick += dgvClientes_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 480);
            Controls.Add(lblNombre);
            Controls.Add(lblTelefono);
            Controls.Add(txtNombre);
            Controls.Add(txtTelefono);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvClientes);
            Name = "FrmClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clientes";
            Load += FrmClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNombre;
        private Label lblTelefono;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dgvClientes;
    }
}