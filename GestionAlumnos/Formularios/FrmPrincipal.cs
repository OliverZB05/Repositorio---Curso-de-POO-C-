using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Clases;

namespace Formularios
{
    public partial class FrmPrincipal : Form
    {
        private readonly DataAlumno dataAlumno = new DataAlumno();

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void cargarAlumnoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAlumno frmAlumno = new FrmAlumno();
            if (frmAlumno.ShowDialog() == DialogResult.OK && frmAlumno.AlumnoFormulario != null)
            {
                try
                {
                    int legajoGenerado = dataAlumno.InsertarAlumno(frmAlumno.AlumnoFormulario);
                    MessageBox.Show(
                        $"Alumno agregado correctamente con el legajo Nº {legajoGenerado}.",
                        "Alta exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo guardar el alumno en la base de datos:\n" + ex.Message,
                        "Error de base de datos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void listarAlumnosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLista frmListado = new FrmLista(dataAlumno);
            frmListado.ShowDialog();
        }

        private void guardarXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                List<Alumno> lista = dataAlumno.SeleccionarAlumnos();

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Archivos XML (*.xml)|*.xml";
                    sfd.Title = "Guardar listado de alumnos en XML";
                    sfd.FileName = "alumnos.xml";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        Serializadora.EscribirXML(lista, sfd.FileName);
                        MessageBox.Show(
                            $"Se guardaron {lista.Count} alumno(s) correctamente en XML.",
                            "Exportación XML",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar el listado en XML:\n" + ex.Message,
                    "Error de exportación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void recuperarXMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivos XML (*.xml)|*.xml";
                ofd.Title = "Recuperar listado de alumnos desde XML";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<Alumno> alumnosXml = Serializadora.LeerXML(ofd.FileName);
                        List<Alumno> alumnosExistentes = dataAlumno.SeleccionarAlumnos();

                        int insertados = 0;
                        int duplicados = 0;

                        foreach (Alumno alumnoXml in alumnosXml)
                        {
                            bool existe = alumnosExistentes.Any(a =>
                                string.Equals(a.Nombre.Trim(), alumnoXml.Nombre.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                string.Equals(a.Apellido.Trim(), alumnoXml.Apellido.Trim(), StringComparison.OrdinalIgnoreCase));

                            if (existe)
                            {
                                duplicados++;
                                continue;
                            }

                            Alumno nuevo = new Alumno(
                                alumnoXml.Nombre.Trim(),
                                alumnoXml.Apellido.Trim(),
                                alumnoXml.Nota);

                            dataAlumno.InsertarAlumno(nuevo);
                            alumnosExistentes.Add(nuevo);
                            insertados++;
                        }

                        MessageBox.Show(
                            $"Recuperación desde XML completada.\n" +
                            $"Registros incorporados a MySQL: {insertados}\n" +
                            $"Registros duplicados omitidos: {duplicados}",
                            "Importación XML",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error al recuperar el listado desde XML:\n" + ex.Message,
                            "Error de importación",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
