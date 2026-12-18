namespace Autolavado.Views
{
    partial class FrmTrabajos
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
            lblVehiculo = new Label();
            lblServicio = new Label();
            lblEmpleado = new Label();
            lblPrecio = new Label();
            lblEstado = new Label();
            lblTotal = new Label();
            cmbVehiculo = new ComboBox();
            cmbServicio = new ComboBox();
            cmbEmpleado = new ComboBox();
            cmbEstado = new ComboBox();
            txtPrecio = new TextBox();
            btnRegistrar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            dgvTrabajos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTrabajos).BeginInit();
            SuspendLayout();

            lblVehiculo.AutoSize = true;
            lblVehiculo.Location = new Point(20, 20);
            lblVehiculo.Name = "lblVehiculo";
            lblVehiculo.Text = "Vehículo (patente)";

            lblServicio.AutoSize = true;
            lblServicio.Location = new Point(240, 20);
            lblServicio.Name = "lblServicio";
            lblServicio.Text = "Servicio";

            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(480, 20);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Text = "Empleado";

            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(20, 80);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Text = "Precio";

            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(160, 80);
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Estado";

            cmbVehiculo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehiculo.Location = new Point(20, 42);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(200, 28);

            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.Location = new Point(240, 42);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(220, 28);

            cmbEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpleado.Location = new Point(480, 42);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(200, 28);

            txtPrecio.Location = new Point(20, 102);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(120, 27);

            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Items.AddRange(new object[] { "Pendiente", "Terminado" });
            cmbEstado.Location = new Point(160, 102);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(140, 28);

            btnRegistrar.Location = new Point(330, 97);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(100, 35);
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Click += btnRegistrar_Click;

            btnModificar.Location = new Point(440, 97);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(100, 35);
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;

            btnEliminar.Location = new Point(550, 97);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 35);
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;

            dgvTrabajos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTrabajos.AllowUserToAddRows = false;
            dgvTrabajos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrabajos.Location = new Point(20, 150);
            dgvTrabajos.Name = "dgvTrabajos";
            dgvTrabajos.ReadOnly = true;
            dgvTrabajos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrabajos.Size = new Size(680, 290);
            dgvTrabajos.CellClick += dgvTrabajos_CellClick;

            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 452);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Recaudado hoy: $0";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 490);
            Controls.Add(lblVehiculo);
            Controls.Add(lblServicio);
            Controls.Add(lblEmpleado);
            Controls.Add(lblPrecio);
            Controls.Add(lblEstado);
            Controls.Add(cmbVehiculo);
            Controls.Add(cmbServicio);
            Controls.Add(cmbEmpleado);
            Controls.Add(txtPrecio);
            Controls.Add(cmbEstado);
            Controls.Add(btnRegistrar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvTrabajos);
            Controls.Add(lblTotal);
            Name = "FrmTrabajos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trabajos";
            Load += FrmTrabajos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTrabajos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblVehiculo;
        private Label lblServicio;
        private Label lblEmpleado;
        private Label lblPrecio;
        private Label lblEstado;
        private Label lblTotal;
        private ComboBox cmbVehiculo;
        private ComboBox cmbServicio;
        private ComboBox cmbEmpleado;
        private ComboBox cmbEstado;
        private TextBox txtPrecio;
        private Button btnRegistrar;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dgvTrabajos;
    }
}