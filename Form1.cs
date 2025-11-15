using PreparacionExamen.Models;

namespace PreparacionExamen
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            limpiarPantalla();
        }

        private void limpiarPantalla()
        {
            txtApellidos.Clear();
            txtNombres.Clear();
            txtMail.Clear();
            txtCelular.Clear();
            txtNumeroDocumento.Clear();
            lblEstado.Text = "";
            rbSexoF.Checked = false;
            rbSexoM.Checked = false;
            cmbTipoDocumento.SelectedIndex = -1;
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if (validaciones())
            {
                crearCliente();
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            limpiarPantalla();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (validaciones())
            {
                actualizarCliente();
            }
        }


        private bool validaciones()
        {
            if (cmbTipoDocumento.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbTipoDocumento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroDocumento.Text))
            {
                MessageBox.Show("Debe ingresar un número de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumeroDocumento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombres.Text))
            {
                MessageBox.Show("Debe ingresar los nombres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombres.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Debe ingresar los apellidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtApellidos.Focus();
                return false;
            }

            if (!rbSexoF.Checked && !rbSexoM.Checked)
            {
                MessageBox.Show("Debe seleccionar un sexo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rbSexoF.Focus();
                return false;
            }


            if (string.IsNullOrWhiteSpace(txtCelular.Text))
            {
                MessageBox.Show("Debe ingresar un número de celular", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCelular.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMail.Text))
            {
                MessageBox.Show("Debe ingresar un correo electrónico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMail.Focus();
                return false;
            }


            return true;
        }

        private void btnInactivar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de inactivar el cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                inactivarCliente();
            }
        }


        /////////////////////////
        private string SexoSeleccionado()
        {
            if (rbSexoM.Checked)
            {
                return "M";
            }
            else if (rbSexoF.Checked)
            {
                return "F";
            }
            else
            {
                return null;
            }
        }

        private void PintarEstado(string estado)
        {
            if (estado == "A")
            {
                lblEstado.Text = "Activo";
                lblEstado.ForeColor = Color.Green;
                lblEstado.Font = new Font(lblEstado.Font, FontStyle.Bold);
            }
            else if (estado == "I")
            {
                lblEstado.Text = "Inactivo";
                lblEstado.ForeColor = Color.Red;
                lblEstado.Font = new Font(lblEstado.Font, FontStyle.Bold);
            }
            else
            {
                lblEstado.Text = "";
                lblEstado.ForeColor = SystemColors.ControlText;
                lblEstado.Font = new Font(lblEstado.Font, FontStyle.Regular);
            }
        }

        private void LlenarFormulario(Cliente c)
        {
            if (c.TipoDocumento == "C")
            {
                cmbTipoDocumento.SelectedItem = "CEDULA";
            }
            else
            {
                cmbTipoDocumento.SelectedItem = "RUC";
            }
            txtNumeroDocumento.Text = c.NumeroDocumento;
            txtNombres.Text = c.Nombres;
            txtApellidos.Text = c.Apellidos;
            rbSexoM.Checked = c.Sexo == "M";
            rbSexoF.Checked = c.Sexo == "F";
            txtCelular.Text = c.Celular;
            txtMail.Text = c.Mail;
            PintarEstado(c.Estado);
        }

        private Cliente ConstruirClienteDesdeFormulario()
        {
            return new Cliente
            {
                NumeroDocumento = txtNumeroDocumento.Text.Trim(),
                TipoDocumento = (cmbTipoDocumento.SelectedItem?.ToString() ?? "").Trim().Substring(0, 1),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Sexo = SexoSeleccionado(),
                Celular = txtCelular.Text.Trim(),
                Mail = txtMail.Text.Trim(),
                Estado = "A"
            };
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            var numero = txtNumeroDocumento.Text.Trim();
            if (string.IsNullOrWhiteSpace(numero))
            {
                MessageBox.Show("Ingrese el número de documento para consultar.");
                return;
            }

            using var db = new AppDbContext();
            var cli = db.Clientes.Find(numero);

            if (cli == null)
            {
                MessageBox.Show("No se encontró el cliente. Puede crearlo.");
                txtNumeroDocumento.ReadOnly = false;
                lblEstado.Text = "";
                return;
            }

            LlenarFormulario(cli);
        }


        private void crearCliente()
        {
            using var db = new AppDbContext();

            var numero = txtNumeroDocumento.Text.Trim();
            if (db.Clientes.Any(x => x.NumeroDocumento == numero))
            {
                MessageBox.Show("Ya existe un cliente con ese número de documento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cli = ConstruirClienteDesdeFormulario();
            db.Clientes.Add(cli);
            db.SaveChanges();

            PintarEstado(cli.Estado);
            MessageBox.Show("Cliente creado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void actualizarCliente()
        {
            using var db = new AppDbContext();

            var numero = txtNumeroDocumento.Text.Trim();
            var cli = db.Clientes.Find(numero);

            if (cli == null)
            {
                MessageBox.Show("No se encontró el cliente a actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cli.TipoDocumento = (cmbTipoDocumento.SelectedItem?.ToString() ?? "").Trim().Substring(0, 1);
            cli.Nombres = txtNombres.Text.Trim();
            cli.Apellidos = txtApellidos.Text.Trim();
            cli.Sexo = SexoSeleccionado();
            cli.Celular = txtCelular.Text.Trim();
            cli.Mail = txtMail.Text.Trim();
            cli.FechaModificacion = DateTime.Now;

            db.SaveChanges();

            PintarEstado(cli.Estado);
            MessageBox.Show("Cliente actualizado correctamente.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void inactivarCliente()
        {
            using var db = new AppDbContext();

            var numero = txtNumeroDocumento.Text.Trim();
            var cli = db.Clientes.Find(numero);

            if (cli == null)
            {
                MessageBox.Show("No se encontró el cliente.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cli.Estado == "I")
            {
                MessageBox.Show("El cliente ya está inactivo.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cli.Estado = "I";
            cli.FechaModificacion = DateTime.Now;
            db.SaveChanges();

            PintarEstado(cli.Estado);
            MessageBox.Show("Cliente inactivado.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
