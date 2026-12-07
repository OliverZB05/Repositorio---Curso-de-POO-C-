namespace Formularios
{
    partial class FrmAlumno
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnAceptar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            txtLegajo = new TextBox();
            txtNombre = new TextBox();
            label2 = new Label();
            txtApellido = new TextBox();
            label3 = new Label();
            txtNota = new TextBox();
            label4 = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(42, 195);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(95, 36);
            btnAceptar.TabIndex = 8;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.CausesValidation = false;
            btnCancelar.Location = new Point(165, 195);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(95, 36);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 22);
            label1.Name = "label1";
            label1.Size = new Size(56, 21);
            label1.TabIndex = 0;
            label1.Text = "Legajo";
            // 
            // txtLegajo
            // 
            txtLegajo.Enabled = false;
            txtLegajo.Location = new Point(113, 19);
            txtLegajo.Name = "txtLegajo";
            txtLegajo.Size = new Size(165, 29);
            txtLegajo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 64);
            label2.Name = "label2";
            label2.Size = new Size(68, 21);
            label2.TabIndex = 2;
            label2.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(113, 61);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(165, 29);
            txtNombre.TabIndex = 3;
            txtNombre.Validating += txtNombre_Validating;
            txtNombre.Validated += Control_Validated;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 106);
            label3.Name = "label3";
            label3.Size = new Size(67, 21);
            label3.TabIndex = 4;
            label3.Text = "Apellido";
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(113, 103);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(165, 29);
            txtApellido.TabIndex = 5;
            txtApellido.Validating += txtApellido_Validating;
            txtApellido.Validated += Control_Validated;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 148);
            label4.Name = "label4";
            label4.Size = new Size(44, 21);
            label4.TabIndex = 6;
            label4.Text = "Nota";
            // 
            // txtNota
            // 
            txtNota.Location = new Point(113, 145);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(165, 29);
            txtNota.TabIndex = 7;
            txtNota.Validating += txtNota_Validating;
            txtNota.Validated += Control_Validated;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // FrmAlumno
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            CancelButton = btnCancelar;
            ClientSize = new Size(315, 255);
            Controls.Add(txtNota);
            Controls.Add(label4);
            Controls.Add(txtApellido);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(txtLegajo);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmAlumno";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Alumno";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAceptar;
        private Button btnCancelar;
        private Label label1;
        private TextBox txtLegajo;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtApellido;
        private Label label3;
        private TextBox txtNota;
        private Label label4;
        private ErrorProvider errorProvider1;
    }
}