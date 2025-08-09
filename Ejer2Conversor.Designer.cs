namespace IntroduccionWinForms
{
    partial class Ejer2Conversor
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtbxTemperatura = new TextBox();
            label2 = new Label();
            cbConversion = new ComboBox();
            btnConvertir = new Button();
            epErrorDatos = new ErrorProvider(components);
            lblResultado = new Label();
            ((System.ComponentModel.ISupportInitialize)epErrorDatos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Emoji", 15.75F, FontStyle.Bold);
            label1.Location = new Point(135, 30);
            label1.Name = "label1";
            label1.Size = new Size(288, 28);
            label1.TabIndex = 0;
            label1.Text = "Conversor de temperaturas";
            // 
            // txtbxTemperatura
            // 
            txtbxTemperatura.Location = new Point(232, 97);
            txtbxTemperatura.Name = "txtbxTemperatura";
            txtbxTemperatura.Size = new Size(76, 23);
            txtbxTemperatura.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 105);
            label2.Name = "label2";
            label2.Size = new Size(125, 15);
            label2.TabIndex = 2;
            label2.Text = "Ingrese la temperatura";
            // 
            // cbConversion
            // 
            cbConversion.FormattingEnabled = true;
            cbConversion.Items.AddRange(new object[] { "Celsius a Fahrenheit", "Fahrenheit a Celsius" });
            cbConversion.Location = new Point(232, 126);
            cbConversion.Name = "cbConversion";
            cbConversion.Size = new Size(121, 23);
            cbConversion.TabIndex = 3;
            cbConversion.Text = "Seleccione";
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(232, 223);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(75, 23);
            btnConvertir.TabIndex = 4;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // epErrorDatos
            // 
            epErrorDatos.ContainerControl = this;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(219, 182);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 15);
            lblResultado.TabIndex = 5;
            // 
            // Ejer2Conversor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 258);
            Controls.Add(lblResultado);
            Controls.Add(btnConvertir);
            Controls.Add(cbConversion);
            Controls.Add(label2);
            Controls.Add(txtbxTemperatura);
            Controls.Add(label1);
            Name = "Ejer2Conversor";
            Text = "Ejer2Conversor";
            ((System.ComponentModel.ISupportInitialize)epErrorDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtbxTemperatura;
        private Label label2;
        private ComboBox cbConversion;
        private Button btnConvertir;
        private ErrorProvider epErrorDatos;
        private Label lblResultado;
    }
}