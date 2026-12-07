using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Clases;

namespace Formularios
{
    public partial class FrmLista : Form
    {
        private readonly DataAlumno dataAlumno;

        public FrmLista() : this(new DataAlumno())
        {
        }

        public FrmLista(DataAlumno dataAlumno)
        {
            InitializeComponent();
            this.dataAlumno = dataAlumno ?? new DataAlumno();
            CargarAlumnos();
        }

        private void CargarAlumnos()
        {
            try
            {
                List<Alumno> alumnos = dataAlumno.SeleccionarAlumnos();
                listBox1.Items.Clear();

                foreach (Alumno alumno in alumnos)
                {
                    listBox1.Items.Add(alumno);
                }

                ActualizarEstadoBotones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el listado de alumnos desde MySQL:\n" + ex.Message,
                    "Error de base de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                ActualizarEstadoBotones();
            }
        }

        private void ActualizarEstadoBotones()
        {
            bool haySeleccion = listBox1.SelectedItem is Alumno;
            btnModificar.Enabled = haySeleccion;
            btnEliminar.Enabled = haySeleccion;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotones();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is not Alumno seleccionado)
            {
                MessageBox.Show(
                    "Debe seleccionar un alumno para modificar.",
                    "Selección requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Alumno copiaParaEditar = new Alumno(
                seleccionado.Legajo,
                seleccionado.Nombre,
                seleccionado.Apellido,
                seleccionado.Nota);

            FrmAlumno frmMod = new FrmAlumno(copiaParaEditar);

            if (frmMod.ShowDialog() == DialogResult.OK && frmMod.AlumnoFormulario != null)
            {
                try
                {
                    int afectados = dataAlumno.ModificarAlumno(frmMod.AlumnoFormulario);
                    if (afectados > 0)
                    {
                        MessageBox.Show(
                            "Alumno modificado correctamente.",
                            "Modificación exitosa",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "No se encontró el registro en la base de datos.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }

                    CargarAlumnos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al modificar el alumno en MySQL:\n" + ex.Message,
                        "Error de base de datos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is not Alumno seleccionado)
            {
                MessageBox.Show(
                    "Debe seleccionar un alumno para eliminar.",
                    "Selección requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult rta = MessageBox.Show(
                $"¿Está seguro de que desea eliminar al alumno {seleccionado.Nombre} {seleccionado.Apellido} (Legajo {seleccionado.Legajo})?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (rta == DialogResult.Yes)
            {
                try
                {
                    int afectados = dataAlumno.EliminarAlumno(seleccionado.Legajo);
                    if (afectados > 0)
                    {
                        MessageBox.Show(
                            "Alumno eliminado correctamente.",
                            "Eliminación exitosa",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "No se encontró el registro a eliminar en la base de datos.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }

                    CargarAlumnos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al eliminar el alumno en MySQL:\n" + ex.Message,
                        "Error de base de datos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}