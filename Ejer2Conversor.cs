using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IntroduccionWinForms
{
    public partial class Ejer2Conversor : Form
    {
        public Ejer2Conversor()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            epErrorDatos.Clear();
            lblResultado.Text = "";
            if (!int.TryParse(txtbxTemperatura.Text, out int temperatura))
            {
                epErrorDatos.SetError(txtbxTemperatura, "Ingrese un numero valido");
                return;
            }

            if (cbConversion.SelectedIndex == -1)
            {
                epErrorDatos.SetError(cbConversion, "Debe seleccionar una opcion valida");
            }else if (cbConversion.SelectedIndex == 0)
            {
                
                double fahrenheit = (temperatura * 9 / 5) + 32;
                lblResultado.Text = $"La conversion de {temperatura} °C = {fahrenheit} °F";
            }
            else if (cbConversion.SelectedIndex == 1)
            {
                double celsius = (temperatura - 32) * 5 / 9;
                lblResultado.Text = $"La conversion de {temperatura} °F = {celsius} °C";
            }
            else
            {
                epErrorDatos.SetError(cbConversion, "Opcion no valida");

            }
        }
    }
}
