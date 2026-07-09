using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CheckBoxRadioButtonApp
{
    public partial class MainForm : Form
    {
        // Variable para saber si debemos preguntar antes de salir
        private bool preguntarAlCerrar = false;

        public MainForm()
        {
            InitializeComponent();

            this.FormClosing += MainForm_FormClosing;
        }

        // Botón para abrir la configuración se llama button1
        private void button1_Click(object sender, EventArgs e)
        {
            SettingsForm config = new SettingsForm();

            // Abrimos la ventana y verificamos si el usuario le dio a "Guardar" (DialogResult.OK)
            if (config.ShowDialog() == DialogResult.OK)
            {
                // 1. Aplicar Top Most
                this.TopMost = config.AplicarTopMost;

                // 2. Aplicar Color de fondo (Solo si eligió uno válido)
                if (config.ColorFondo != Color.Empty)
                {
                    this.BackColor = config.ColorFondo;
                }

                // 3. Guardar comportamiento de cierre
                this.preguntarAlCerrar = config.ConfirmarCierre;

                // 4. Lógica de Base de datos
                if (config.ConectarBD)
                {
                    MessageBox.Show($"Conexión establecida con éxito a: {config.GestorBD}", "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // Solo preguntamos si el usuario activó la opción en la configuración
            if (preguntarAlCerrar)
            {
                DialogResult respuesta = MessageBox.Show("¿Está seguro que desea cerrar la aplicación?", "Confirmar Cierre", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.No)
                {
                    e.Cancel = true; // Esto detiene el cierre y mantiene la ventana abierta
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SettingsForm config = new SettingsForm();

            if (config.ShowDialog() == DialogResult.OK)
            {
                this.TopMost = config.AplicarTopMost;

                if (config.ColorFondo != Color.Empty)
                {
                    this.BackColor = config.ColorFondo;
                }

                // Aquí usamos la variable que conectamos para el cierre
                // (Asegúrate de que en la parte de arriba de tu clase esté: private bool preguntarAlCerrar = false;)
                this.preguntarAlCerrar = config.ConfirmarCierre;

                if (config.ConectarBD)
                {
                    MessageBox.Show($"Conexión establecida con éxito a: {config.GestorBD}", "Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}