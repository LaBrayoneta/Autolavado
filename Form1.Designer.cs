namespace Autolavado
{
    partial class Form1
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
            lblTitulo = new Label();
            btnTrabajos = new Button();
            btnClientes = new Button();
            btnVehiculos = new Button();
            btnServicios = new Button();
            btnEmpleados = new Button();
            SuspendLayout();

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(70, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Autolavado";

            btnTrabajos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTrabajos.Location = new Point(50, 80);
            btnTrabajos.Name = "btnTrabajos";
            btnTrabajos.Size = new Size(220, 55);
            btnTrabajos.Text = "Trabajos";
            btnTrabajos.Click += btnTrabajos_Click;

            btnClientes.Location = new Point(50, 150);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(220, 45);
            btnClientes.Text = "Clientes";
            btnClientes.Click += btnClientes_Click;

            btnVehiculos.Location = new Point(50, 205);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(220, 45);
            btnVehiculos.Text = "Vehículos";
            btnVehiculos.Click += btnVehiculos_Click;

            btnServicios.Location = new Point(50, 260);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(220, 45);
            btnServicios.Text = "Servicios";
            btnServicios.Click += btnServicios_Click;

            btnEmpleados.Location = new Point(50, 315);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(220, 45);
            btnEmpleados.Text = "Empleados";
            btnEmpleados.Click += btnEmpleados_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 390);
            Controls.Add(lblTitulo);
            Controls.Add(btnTrabajos);
            Controls.Add(btnClientes);
            Controls.Add(btnVehiculos);
            Controls.Add(btnServicios);
            Controls.Add(btnEmpleados);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Autolavado - Menú principal";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitulo;
        private Button btnTrabajos;
        private Button btnClientes;
        private Button btnVehiculos;
        private Button btnServicios;
        private Button btnEmpleados;
    }
}