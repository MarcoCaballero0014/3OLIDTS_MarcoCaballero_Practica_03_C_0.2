using System;
using System.Windows.Forms;

namespace _3OLIDTS_MarcoCaballero_Practica_03_C_0._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double celsius, fahrenheit, kelvin;

            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    celsius = Convert.ToDouble(tbCelsius.Text);
                    fahrenheit = (celsius * 9 / 5) + 32;
                    kelvin = celsius + 273.15;
                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    fahrenheit = Convert.ToDouble(tbFahrenheit.Text);
                    celsius = (fahrenheit - 32) * 5 / 9;
                    kelvin = celsius + 273.15;
                    tbCelsius.Text = celsius.ToString("F2");
                    tbKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    kelvin = Convert.ToDouble(tbKelvin.Text);
                    celsius = kelvin - 273.15;
                    fahrenheit = (celsius * 9 / 5) + 32;
                    tbCelsius.Text = celsius.ToString("F2");
                    tbFahrenheit.Text = fahrenheit.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingrese un valor en alguna caja de texto.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show("Ingrese un número válido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
        }

        private void tbFahrenheit_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
