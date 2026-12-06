using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ConversorTemperatura
{
    // ============================================================
    //  CLASE DE NEGOCIO
    // ============================================================
    public class Temperatura
    {
        public const double CeroAbsoluto = -273.15;

        private double _celsius;

        public double Celsius
        {
            get => _celsius;
            set
            {
                if (double.IsNaN(value) || double.IsInfinity(value))
                    throw new ArgumentException("La temperatura no es un valor numérico válido.");
                if (value < CeroAbsoluto)
                    throw new ArgumentException("No puede haber temperaturas menores al cero absoluto (-273.15 °C).");
                _celsius = value;
            }
        }

        public double Fahrenheit => (Celsius * 9.0 / 5.0) + 32.0;
        public double Kelvin     => Celsius + 273.15;
    }

    // ============================================================
    //  INTERFAZ GRÁFICA
    // ============================================================
    public class FormTemperatura : Form
    {
        private TextBox txtCelsius;
        private Button btnConvertir;
        private Label lblFahrenheit, lblKelvin;

        public FormTemperatura()
        {
            Text = "Conversor Multi-Temperatura";
            ClientSize = new Size(380, 230);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(new Label { Text = "Temperatura en °C:", Left = 20, Top = 24, Width = 130 });
            txtCelsius = new TextBox { Left = 155, Top = 20, Width = 190 };
            Controls.Add(txtCelsius);

            btnConvertir = new Button { Text = "Convertir", Left = 20, Top = 65, Width = 325, Height = 35 };
            btnConvertir.Click += BtnConvertir_Click;
            Controls.Add(btnConvertir);

            lblFahrenheit = new Label
            {
                Left = 20, Top = 120, Width = 325, Height = 30,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), Text = "Fahrenheit: -"
            };
            lblKelvin = new Label
            {
                Left = 20, Top = 160, Width = 325, Height = 30,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), Text = "Kelvin: -"
            };
            Controls.AddRange(new Control[] { lblFahrenheit, lblKelvin });

            AcceptButton = btnConvertir;
        }

        private void BtnConvertir_Click(object sender, EventArgs e)
        {
            string texto = txtCelsius.Text.Trim().Replace(',', '.');

            if (!double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
            {
                MessageBox.Show("Ingrese un número válido.", "Dato inválido",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var t = new Temperatura { Celsius = valor };
                lblFahrenheit.Text = $"Fahrenheit: {t.Fahrenheit:N2} °F";
                lblKelvin.Text     = $"Kelvin: {t.Kelvin:N2} K";
            }
            catch (ArgumentException ex)
            {
                lblFahrenheit.Text = "Fahrenheit: -";
                lblKelvin.Text = "Kelvin: -";
                MessageBox.Show(ex.Message, "Validación física", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormTemperatura());
        }
    }
}
