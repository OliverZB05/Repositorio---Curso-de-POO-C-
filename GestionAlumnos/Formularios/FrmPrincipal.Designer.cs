namespace Formularios
{
    partial class FrmPrincipal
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
            menuStrip1 = new MenuStrip();
            alumnosToolStripMenuItem = new ToolStripMenuItem();
            cargarAlumnoToolStripMenuItem = new ToolStripMenuItem();
            listarAlumnosToolStripMenuItem = new ToolStripMenuItem();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            guardarXMLToolStripMenuItem = new ToolStripMenuItem();
            recuperarXMLToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { alumnosToolStripMenuItem, archivoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 29);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // alumnosToolStripMenuItem
            // 
            alumnosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cargarAlumnoToolStripMenuItem, listarAlumnosToolStripMenuItem });
            alumnosToolStripMenuItem.Name = "alumnosToolStripMenuItem";
            alumnosToolStripMenuItem.Size = new Size(84, 25);
            alumnosToolStripMenuItem.Text = "Alumnos";
            // 
            // cargarAlumnoToolStripMenuItem
            // 
            cargarAlumnoToolStripMenuItem.Name = "cargarAlumnoToolStripMenuItem";
            cargarAlumnoToolStripMenuItem.Size = new Size(200, 26);
            cargarAlumnoToolStripMenuItem.Text = "Cargar alumno";
            cargarAlumnoToolStripMenuItem.Click += cargarAlumnoToolStripMenuItem_Click;
            // 
            // listarAlumnosToolStripMenuItem
            // 
            listarAlumnosToolStripMenuItem.Name = "listarAlumnosToolStripMenuItem";
            listarAlumnosToolStripMenuItem.Size = new Size(200, 26);
            listarAlumnosToolStripMenuItem.Text = "Listar alumnos";
            listarAlumnosToolStripMenuItem.Click += listarAlumnosToolStripMenuItem_Click;
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { guardarXMLToolStripMenuItem, recuperarXMLToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(73, 25);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // guardarXMLToolStripMenuItem
            // 
            guardarXMLToolStripMenuItem.Name = "guardarXMLToolStripMenuItem";
            guardarXMLToolStripMenuItem.Size = new Size(240, 26);
            guardarXMLToolStripMenuItem.Text = "Guardar listado en XML";
            guardarXMLToolStripMenuItem.Click += guardarXMLToolStripMenuItem_Click;
            // 
            // recuperarXMLToolStripMenuItem
            // 
            recuperarXMLToolStripMenuItem.Name = "recuperarXMLToolStripMenuItem";
            recuperarXMLToolStripMenuItem.Size = new Size(240, 26);
            recuperarXMLToolStripMenuItem.Text = "Recuperar listado desde XML";
            recuperarXMLToolStripMenuItem.Click += recuperarXMLToolStripMenuItem_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestión de Alumnos";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem alumnosToolStripMenuItem;
        private ToolStripMenuItem cargarAlumnoToolStripMenuItem;
        private ToolStripMenuItem listarAlumnosToolStripMenuItem;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem guardarXMLToolStripMenuItem;
        private ToolStripMenuItem recuperarXMLToolStripMenuItem;
    }
}
