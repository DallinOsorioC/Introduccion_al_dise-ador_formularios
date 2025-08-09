namespace IntroduccionWinForms
{
    public partial class TestApp : Form
    {
        public TestApp()
        {
            InitializeComponent();
        }

        private void TestApp_Load(object sender, EventArgs e)
        {

        }

        private void btnbienvenida_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
            {
                MessageBox.Show("El nombre no puede estar vacio", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxNombre.Focus();
                return;
            }

            if (!int.TryParse(textBoxEdad.Text, out int edad))
            {
                MessageBox.Show("La edad debe ser un numero", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxEdad.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxCorreo.Text) || !textBoxCorreo.Text.Contains("@"))
            {
                MessageBox.Show("El correo debe ser valido", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxCorreo.Focus();
                return;
            }

                MessageBox.Show($"Bienvenido a la aplicacion de test USPG {textBoxNombre.Text}", "Saludo", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
    }
}
