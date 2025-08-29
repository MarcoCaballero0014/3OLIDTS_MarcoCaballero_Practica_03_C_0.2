using System.Windows.Forms;

namespace _3OLIDTS_MarcoCaballero_Practica_03_C_0._2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblCelsius;
        private Label lblFahrenheit;
        private Label lblKelvin;
        private TextBox tbCelsius;
        private TextBox tbFahrenheit;
        private TextBox tbKelvin;
        private Button btnCalcular;
        private Button btnLimpiar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblCelsius = new Label();
            lblFahrenheit = new Label();
            lblKelvin = new Label();
            tbCelsius = new TextBox();
            tbFahrenheit = new TextBox();
            tbKelvin = new TextBox();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(128, 128, 255);
            lblTitulo.Location = new Point(89, 27);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(336, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Calculadora de Temperatura";
            // 
            // lblCelsius
            // 
            lblCelsius.AutoSize = true;
            lblCelsius.BackColor = Color.Transparent;
            lblCelsius.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCelsius.ForeColor = Color.FromArgb(255, 255, 128);
            lblCelsius.Location = new Point(89, 100);
            lblCelsius.Name = "lblCelsius";
            lblCelsius.Size = new Size(82, 28);
            lblCelsius.TabIndex = 1;
            lblCelsius.Text = "Celsius:";
            // 
            // lblFahrenheit
            // 
            lblFahrenheit.AutoSize = true;
            lblFahrenheit.BackColor = Color.Transparent;
            lblFahrenheit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFahrenheit.ForeColor = Color.FromArgb(128, 255, 128);
            lblFahrenheit.Location = new Point(46, 153);
            lblFahrenheit.Name = "lblFahrenheit";
            lblFahrenheit.Size = new Size(117, 28);
            lblFahrenheit.TabIndex = 2;
            lblFahrenheit.Text = "Fahrenheit:";
            // 
            // lblKelvin
            // 
            lblKelvin.AutoSize = true;
            lblKelvin.BackColor = Color.Transparent;
            lblKelvin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKelvin.ForeColor = Color.FromArgb(255, 192, 128);
            lblKelvin.Location = new Point(87, 204);
            lblKelvin.Name = "lblKelvin";
            lblKelvin.Size = new Size(76, 28);
            lblKelvin.TabIndex = 3;
            lblKelvin.Text = "Kelvin:";
            // 
            // tbCelsius
            // 
            tbCelsius.Location = new Point(169, 100);
            tbCelsius.Margin = new Padding(3, 4, 3, 4);
            tbCelsius.Name = "tbCelsius";
            tbCelsius.Size = new Size(228, 27);
            tbCelsius.TabIndex = 4;
            // 
            // tbFahrenheit
            // 
            tbFahrenheit.Location = new Point(169, 154);
            tbFahrenheit.Margin = new Padding(3, 4, 3, 4);
            tbFahrenheit.Name = "tbFahrenheit";
            tbFahrenheit.Size = new Size(228, 27);
            tbFahrenheit.TabIndex = 5;
            tbFahrenheit.TextChanged += tbFahrenheit_TextChanged;
            // 
            // tbKelvin
            // 
            tbKelvin.Location = new Point(169, 204);
            tbKelvin.Margin = new Padding(3, 4, 3, 4);
            tbKelvin.Name = "tbKelvin";
            tbKelvin.Size = new Size(228, 27);
            tbKelvin.TabIndex = 6;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.GradientActiveCaption;
            btnCalcular.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(137, 267);
            btnCalcular.Margin = new Padding(3, 4, 3, 4);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(103, 47);
            btnCalcular.TabIndex = 7;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Red;
            btnLimpiar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(263, 267);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(103, 47);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo_de_pantalla_abstracto_de_nebulosa_ultra_detallado_4;
            ClientSize = new Size(608, 406);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCalcular);
            Controls.Add(tbKelvin);
            Controls.Add(tbFahrenheit);
            Controls.Add(tbCelsius);
            Controls.Add(lblKelvin);
            Controls.Add(lblFahrenheit);
            Controls.Add(lblCelsius);
            Controls.Add(lblTitulo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Temperatura";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
