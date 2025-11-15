namespace PreparacionExamen
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cmbTipoDocumento = new ComboBox();
            txtNumeroDocumento = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            rbSexoM = new RadioButton();
            rbSexoF = new RadioButton();
            txtCelular = new TextBox();
            txtMail = new TextBox();
            lblEstado = new Label();
            panel1 = new Panel();
            btnConsultar = new Button();
            panel2 = new Panel();
            btnNuevo = new Button();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnInactivar = new Button();
            btnActualizar = new Button();
            btnCrear = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(14, 9);
            label1.Name = "label1";
            label1.Size = new Size(161, 25);
            label1.TabIndex = 0;
            label1.Text = "Tipo Documento:";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(14, 247);
            label2.Name = "label2";
            label2.Size = new Size(161, 25);
            label2.TabIndex = 1;
            label2.Text = "Estado:";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(14, 212);
            label3.Name = "label3";
            label3.Size = new Size(161, 25);
            label3.TabIndex = 2;
            label3.Text = "Mail:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(14, 181);
            label4.Name = "label4";
            label4.Size = new Size(161, 25);
            label4.TabIndex = 3;
            label4.Text = "Celular:";
            label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(14, 148);
            label5.Name = "label5";
            label5.Size = new Size(161, 25);
            label5.TabIndex = 4;
            label5.Text = "Sexo:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(14, 107);
            label6.Name = "label6";
            label6.Size = new Size(161, 25);
            label6.TabIndex = 5;
            label6.Text = "Apellidos:";
            label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(14, 77);
            label7.Name = "label7";
            label7.Size = new Size(161, 25);
            label7.TabIndex = 6;
            label7.Text = "Nombres:";
            label7.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(14, 43);
            label8.Name = "label8";
            label8.Size = new Size(161, 25);
            label8.TabIndex = 7;
            label8.Text = "Documento:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmbTipoDocumento
            // 
            cmbTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoDocumento.FormattingEnabled = true;
            cmbTipoDocumento.Items.AddRange(new object[] { "CEDULA", "RUC" });
            cmbTipoDocumento.Location = new Point(181, 8);
            cmbTipoDocumento.Name = "cmbTipoDocumento";
            cmbTipoDocumento.Size = new Size(222, 28);
            cmbTipoDocumento.TabIndex = 8;
            // 
            // txtNumeroDocumento
            // 
            txtNumeroDocumento.Location = new Point(181, 42);
            txtNumeroDocumento.Name = "txtNumeroDocumento";
            txtNumeroDocumento.Size = new Size(222, 27);
            txtNumeroDocumento.TabIndex = 9;
            // 
            // txtNombres
            // 
            txtNombres.Location = new Point(181, 75);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(222, 27);
            txtNombres.TabIndex = 10;
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(181, 107);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(222, 27);
            txtApellidos.TabIndex = 11;
            // 
            // rbSexoM
            // 
            rbSexoM.AutoSize = true;
            rbSexoM.Location = new Point(181, 149);
            rbSexoM.Name = "rbSexoM";
            rbSexoM.Size = new Size(103, 24);
            rbSexoM.TabIndex = 12;
            rbSexoM.TabStop = true;
            rbSexoM.Text = "Masculino";
            rbSexoM.UseVisualStyleBackColor = true;
            // 
            // rbSexoF
            // 
            rbSexoF.AutoSize = true;
            rbSexoF.Location = new Point(297, 149);
            rbSexoF.Name = "rbSexoF";
            rbSexoF.Size = new Size(100, 24);
            rbSexoF.TabIndex = 13;
            rbSexoF.TabStop = true;
            rbSexoF.Text = "Femenino";
            rbSexoF.UseVisualStyleBackColor = true;
            // 
            // txtCelular
            // 
            txtCelular.Location = new Point(181, 179);
            txtCelular.Name = "txtCelular";
            txtCelular.Size = new Size(222, 27);
            txtCelular.TabIndex = 14;
            // 
            // txtMail
            // 
            txtMail.Location = new Point(181, 212);
            txtMail.Name = "txtMail";
            txtMail.Size = new Size(222, 27);
            txtMail.TabIndex = 15;
            // 
            // lblEstado
            // 
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstado.Location = new Point(181, 247);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(223, 25);
            lblEstado.TabIndex = 16;
            lblEstado.Text = "Estado";
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnConsultar);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(410, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(213, 286);
            panel1.TabIndex = 17;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.FromArgb(192, 255, 192);
            btnConsultar.Dock = DockStyle.Left;
            btnConsultar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.Location = new Point(0, 0);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(213, 106);
            btnConsultar.TabIndex = 1;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnNuevo);
            panel2.Controls.Add(btnSalir);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(btnInactivar);
            panel2.Controls.Add(btnActualizar);
            panel2.Controls.Add(btnCrear);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 106);
            panel2.Name = "panel2";
            panel2.Size = new Size(213, 180);
            panel2.TabIndex = 0;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(255, 192, 255);
            btnNuevo.Dock = DockStyle.Top;
            btnNuevo.Location = new Point(0, 145);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(213, 29);
            btnNuevo.TabIndex = 5;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(192, 192, 255);
            btnSalir.Dock = DockStyle.Top;
            btnSalir.Location = new Point(0, 116);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(213, 29);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(192, 255, 255);
            btnLimpiar.Dock = DockStyle.Top;
            btnLimpiar.Location = new Point(0, 87);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(213, 29);
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnInactivar
            // 
            btnInactivar.BackColor = Color.FromArgb(224, 224, 224);
            btnInactivar.Dock = DockStyle.Top;
            btnInactivar.Location = new Point(0, 58);
            btnInactivar.Name = "btnInactivar";
            btnInactivar.Size = new Size(213, 29);
            btnInactivar.TabIndex = 2;
            btnInactivar.Text = "Inactivar";
            btnInactivar.UseVisualStyleBackColor = false;
            btnInactivar.Click += btnInactivar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(255, 224, 192);
            btnActualizar.Dock = DockStyle.Top;
            btnActualizar.Location = new Point(0, 29);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(213, 29);
            btnActualizar.TabIndex = 1;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCrear
            // 
            btnCrear.BackColor = Color.FromArgb(255, 192, 192);
            btnCrear.Dock = DockStyle.Top;
            btnCrear.Location = new Point(0, 0);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(213, 29);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(623, 286);
            Controls.Add(panel1);
            Controls.Add(lblEstado);
            Controls.Add(txtMail);
            Controls.Add(txtCelular);
            Controls.Add(rbSexoF);
            Controls.Add(rbSexoM);
            Controls.Add(txtApellidos);
            Controls.Add(txtNombres);
            Controls.Add(txtNumeroDocumento);
            Controls.Add(cmbTipoDocumento);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Clientes";
            Load += frmPrincipal_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cmbTipoDocumento;
        private TextBox txtNumeroDocumento;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private RadioButton rbSexoM;
        private RadioButton rbSexoF;
        private TextBox txtCelular;
        private TextBox txtMail;
        private Label lblEstado;
        private Panel panel1;
        private Panel panel2;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnInactivar;
        private Button btnActualizar;
        private Button btnCrear;
        private Button btnNuevo;
        private Button btnConsultar;
    }
}
