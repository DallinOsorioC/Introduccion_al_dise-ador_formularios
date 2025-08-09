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
    public partial class Ejer1HolaMundo : Form
    {
        public Ejer1HolaMundo()
        {
            InitializeComponent();
        }

        private void btnMostrarMensaje_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "¡Hola, WinForms";
            btnMostrarMensaje.Enabled = false;
        }
    }
}
