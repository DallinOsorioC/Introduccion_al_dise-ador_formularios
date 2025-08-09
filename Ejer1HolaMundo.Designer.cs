namespace IntroduccionWinForms
{
    partial class Ejer1HolaMundo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnMostrarMensaje = new Button();
            lblMensaje = new Label();
            SuspendLayout();
            // 
            // btnMostrarMensaje
            // 
            btnMostrarMensaje.Location = new Point(203, 116);
            btnMostrarMensaje.Name = "btnMostrarMensaje";
            btnMostrarMensaje.Size = new Size(75, 23);
            btnMostrarMensaje.TabIndex = 0;
            btnMostrarMensaje.Text = "Mostrar mensaje";
            btnMostrarMensaje.UseVisualStyleBackColor = true;
            btnMostrarMensaje.Click += btnMostrarMensaje_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Font = new Font("Segoe UI Emoji", 15.75F, FontStyle.Bold);
            lblMensaje.Location = new Point(42, 46);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(447, 28);
            lblMensaje.TabIndex = 1;
            lblMensaje.Text = "Presione el boton para cambiar el mensaje";
            // 
            // Ejer1HolaMundo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(531, 278);
            Controls.Add(lblMensaje);
            Controls.Add(btnMostrarMensaje);
            Name = "Ejer1HolaMundo";
            Text = "Ejer1HolaMundo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMostrarMensaje;
        private Label lblMensaje;
    }
}