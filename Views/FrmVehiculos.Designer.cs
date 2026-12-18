namespace Autolavado.Views
{
    partial class FrmVehiculos
    {
        private System.ComponentModel.IContainer components = null;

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
            lblPatente = new Label();
            lblMarca = new Label();
            lblCliente = new Label();
            txtPatente = new TextBox();
            txtMarca = new TextBox();
            cmbCliente = new ComboBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            dgvVehiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();

            lblPatente.AutoSize = true;
            lblPatente.Location = new Point(20, 20);
            lblPatente.Name = "lblPatente";
            lblPatente.Text = "Patente";

            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(190, 20);
            lblMarca.Name = "lblMarca";
            lblMarca.Text = "Marca y modelo";

            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(410, 20);
            lblCliente.Name = "lblCliente";
            lblCliente.Text = "Cliente (dueño)";

            txtPatente.Location = new Point(20, 42);
            txtPatente.Name = "txtPatente";
            txtPatente.Size = new Size(150, 27);

            txtMarca.Location = new Point(190, 42);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(200, 27);

            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.Location = new Point(410, 42);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(260, 28);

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

            dgvVehiculos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVehiculos.AllowUserToAddRows = false;
            dgvVehiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehiculos.Location = new Point(20, 140);
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehiculos.Size = new Size(660, 320);
            dgvVehiculos.CellClick += dgvVehiculos_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 480);
            Controls.Add(lblPatente);
            Controls.Add(lblMarca);
            Controls.Add(lblCliente);
            Controls.Add(txtPatente);
            Controls.Add(txtMarca);
            Controls.Add(cmbCliente);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvVehiculos);
            Name = "FrmVehiculos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vehículos";
            Load += FrmVehiculos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblPatente;
        private Label lblMarca;
        private Label lblCliente;
        private TextBox txtPatente;
        private TextBox txtMarca;
        private ComboBox cmbCliente;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dgvVehiculos;
    }
}