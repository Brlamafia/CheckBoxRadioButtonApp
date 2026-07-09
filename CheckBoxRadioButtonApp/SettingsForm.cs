using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace CheckBoxRadioButtonApp
{
    public partial class SettingsForm : Form
    {
        // 1. Declaramos las propiedades para pasar los datos a la pantalla principal
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AplicarTopMost { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ColorFondo { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ConfirmarCierre { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ConectarBD { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string? GestorBD { get; set; } // Le agregamos el '?' al string

        public SettingsForm()
        {
            InitializeComponent();
        }


        // "Seleccionar Color"
        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                ColorFondo = colorDialog.Color;
                this.BackColor = colorDialog.Color; // Vista previa del color
            }
        }

        // botón de "Guardar"
        private void button2_Click(object sender, EventArgs e)
        {

            AplicarTopMost = radioButton2.Checked;

            // "Confirmar el cierre"
            ConfirmarCierre = checkBox2.Checked;

            // "Conectarse a BD"
            ConectarBD = checkBox3.Checked;

            // Capturamos el texto del ComboBox
            if (comboBox1.SelectedItem != null)
            {
                GestorBD = comboBox1.SelectedItem.ToString();
            }

            // Indicamos que se guardó correctamente y cerramos
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}