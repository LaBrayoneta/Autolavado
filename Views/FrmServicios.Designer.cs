namespace Autolavado.Views
{
    partial class FrmServicios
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
            lblNombre = new Label();
            lblPrecio = new Label();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            dgvServicios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvServicios).BeginInit();
            SuspendLayout();

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(20, 20);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre del servicio";

            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(290, 20);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Text = "Precio";

            txtNombre.Location = new Point(20, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(250, 27);

            txtPrecio.Location = new Point(290, 42);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(200, 27);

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

            dgvServicios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvServicios.AllowUserToAddRows = false;
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicios.Location = new Point(20, 140);
            dgvServicios.Name = "dgvServicios";
            dgvServicios.ReadOnly = true;
            dgvServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicios.Size = new Size(660, 320);
            dgvServicios.CellClick += dgvServicios_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 480);
            Controls.Add(lblNombre);
            Controls.Add(lblPrecio);
            Controls.Add(txtNombre);
            Controls.Add(txtPrecio);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(dgvServicios);
            Name = "FrmServicios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Servicios";
            Load += FrmServicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvServicios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNombre;
        private Label lblPrecio;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private DataGridView dgvServicios;
    }
}