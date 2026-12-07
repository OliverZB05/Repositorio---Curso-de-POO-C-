using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Clases;

namespace Formularios
{
    public partial class FrmAlumno : Form
    {
        private Alumno? alumnoFormulario;
        private readonly bool esModificacion;

        public FrmAlumno()
        {
            InitializeComponent();
            esModificacion = false;
            this.Text = "Alta de Alumno";
            txtLegajo.Enabled = false;
            txtLegajo.Text = "(Automático)";
        }

        public FrmAlumno(Alumno alumno) : this()
        {
            if (alumno == null)
            {
                throw new ArgumentNullException(nameof(alumno));
            }

            esModificacion = true;
            this.Text = "Modificar Alumno";
            alumnoFormulario = alumno;

            txtLegajo.Text = alumno.Legajo.ToString();
            txtLegajo.Enabled = false;
            txtNombre.Text = alumno.Nombre;
            txtApellido.Text = alumno.Apellido;
            txtNota.Text = alumno.Nota.ToString("0.##", CultureInfo.InvariantCulture);
        }

        public Alumno? AlumnoFormulario => alumnoFormulario;

        private void ValidarTextoNombre(TextBox textBox, string nombreCampo, CancelEventArgs e)
        {
            string texto = textBox.Text;
            string textoLimpio = texto.Trim();

            if (string.IsNullOrWhiteSpace(texto))
            {
                errorProvider1.SetError(textBox, $"El {nombreCampo} no puede estar vacío ni contener solo espacios.");
                e.Cancel = true;
                return;
            }

            if (textoLimpio.Length > 50)
            {
                errorProvider1.SetError(textBox, $"El {nombreCampo} no puede superar los 50 caracteres.");
                e.Cancel = true;
                return;
            }

            if (textoLimpio.Any(char.IsDigit))
            {
                errorProvider1.SetError(textBox, $"El {nombreCampo} no puede contener números.");
                e.Cancel = true;
                return;
            }

            if (!Regex.IsMatch(textoLimpio, @"^[\p{L}\s'\-]+$"))
            {
                errorProvider1.SetError(textBox, $"El {nombreCampo} contiene caracteres especiales no válidos.");
                e.Cancel = true;
                return;
            }
        }

        private void txtNombre_Validating(object? sender, CancelEventArgs e)
        {
            ValidarTextoNombre(txtNombre, "nombre", e);
        }

        private void txtApellido_Validating(object? sender, CancelEventArgs e)
        {
            ValidarTextoNombre(txtApellido, "apellido", e);
        }

        private void txtNota_Validating(object? sender, CancelEventArgs e)
        {
            string texto = txtNota.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
            {
                errorProvider1.SetError(txtNota, "La nota no puede estar vacía.");
                e.Cancel = true;
                return;
            }

            string normalizado = texto.Replace(',', '.');
            if (!double.TryParse(normalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out double nota)
                || double.IsNaN(nota)
                || double.IsInfinity(nota))
            {
                errorProvider1.SetError(txtNota, "La nota debe ser un valor numérico válido.");
                e.Cancel = true;
                return;
            }

            if (nota < 1 || nota > 10)
            {
                errorProvider1.SetError(txtNota, "La nota debe encontrarse dentro del rango de 1 a 10.");
                e.Cancel = true;
                return;
            }
        }

        private void Control_Validated(object? sender, EventArgs e)
        {
            if (sender is Control control)
            {
                errorProvider1.SetError(control, string.Empty);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren(ValidationConstraints.Enabled))
            {
                MessageBox.Show(
                    "Por favor, corrija los campos marcados antes de continuar.",
                    "Validación de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            double nota = double.Parse(txtNota.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture);

            if (esModificacion && alumnoFormulario != null)
            {
                alumnoFormulario.Nombre = nombre;
                alumnoFormulario.Apellido = apellido;
                alumnoFormulario.Nota = nota;
            }
            else
            {
                alumnoFormulario = new Alumno(nombre, apellido, nota);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}