namespace IntroduccionWinForms
{
    partial class TestApp
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblbienvenida = new Label();
            btnbienvenida = new Button();
            lblnombre = new Label();
            textBoxNombre = new TextBox();
            textBoxEdad = new TextBox();
            textBoxCorreo = new TextBox();
            Edadlbl = new Label();
            correolbl = new Label();
            SuspendLayout();
            // 
            // lblbienvenida
            // 
            lblbienvenida.AutoSize = true;
            lblbienvenida.Font = new Font("Segoe UI Emoji", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblbienvenida.Location = new Point(199, 27);
            lblbienvenida.Name = "lblbienvenida";
            lblbienvenida.Size = new Size(417, 28);
            lblbienvenida.TabIndex = 0;
            lblbienvenida.Text = "Bienvenido a la aplicacion de test USPG";
            // 
            // btnbienvenida
            // 
            btnbienvenida.BackColor = SystemColors.ButtonShadow;
            btnbienvenida.Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold);
            btnbienvenida.Location = new Point(510, 382);
            btnbienvenida.Name = "btnbienvenida";
            btnbienvenida.Size = new Size(278, 44);
            btnbienvenida.TabIndex = 1;
            btnbienvenida.Text = "Presionar para saludo";
            btnbienvenida.UseVisualStyleBackColor = false;
            btnbienvenida.Click += btnbienvenida_Click;
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Location = new Point(50, 103);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(57, 15);
            lblnombre.TabIndex = 2;
            lblnombre.Text = "Nombre: ";
            // 
            // textBoxNombre
            // 
            textBoxNombre.Location = new Point(128, 102);
            textBoxNombre.Name = "textBoxNombre";
            textBoxNombre.Size = new Size(206, 23);
            textBoxNombre.TabIndex = 3;
            // 
            // textBoxEdad
            // 
            textBoxEdad.Location = new Point(132, 155);
            textBoxEdad.Name = "textBoxEdad";
            textBoxEdad.Size = new Size(202, 23);
            textBoxEdad.TabIndex = 4;
            // 
            // textBoxCorreo
            // 
            textBoxCorreo.Location = new Point(128, 206);
            textBoxCorreo.Name = "textBoxCorreo";
            textBoxCorreo.Size = new Size(202, 23);
            textBoxCorreo.TabIndex = 5;
            // 
            // Edadlbl
            // 
            Edadlbl.AutoSize = true;
            Edadlbl.Location = new Point(50, 158);
            Edadlbl.Name = "Edadlbl";
            Edadlbl.Size = new Size(39, 15);
            Edadlbl.TabIndex = 6;
            Edadlbl.Text = "Edad: ";
            // 
            // correolbl
            // 
            correolbl.AutoSize = true;
            correolbl.Location = new Point(50, 209);
            correolbl.Name = "correolbl";
            correolbl.Size = new Size(49, 15);
            correolbl.TabIndex = 7;
            correolbl.Text = "Correo: ";
            // 
            // TestApp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(correolbl);
            Controls.Add(Edadlbl);
            Controls.Add(textBoxCorreo);
            Controls.Add(textBoxEdad);
            Controls.Add(textBoxNombre);
            Controls.Add(lblnombre);
            Controls.Add(btnbienvenida);
            Controls.Add(lblbienvenida);
            ForeColor = SystemColors.MenuHighlight;
            Name = "TestApp";
            Text = "TestApp";
            Load += TestApp_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblbienvenida;
        private Button btnbienvenida;
        private Label lblnombre;
        private TextBox textBoxNombre;
        private TextBox textBoxEdad;
        private TextBox textBoxCorreo;
        private Label Edadlbl;
        private Label correolbl;
    }
}
