using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CasaDeCambio
{
    // ============================================================
    //  CLASE DE NEGOCIO
    // ============================================================
    public class Conversor
    {
        private decimal _montoUsd;
        private decimal _tasaHnl;   // cuántos Lempiras vale 1 USD
        private decimal _tasaEur;   // cuántos Euros vale 1 USD

        public decimal MontoUsd
        {
            get => _montoUsd;
            set
            {
                if (value < 0)
                    throw new ArgumentException("No se permiten montos negativos.");
                _montoUsd = value;
            }
        }

        public decimal TasaHnl
        {
            get => _tasaHnl;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("La tasa USD → HNL debe ser mayor que cero.");
                _tasaHnl = value;
            }
        }

        public decimal TasaEur
        {
            get => _tasaEur;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("La tasa USD → EUR debe ser mayor que cero.");
                _tasaEur = value;
            }
        }

        public decimal EnLempiras => MontoUsd * TasaHnl;
        public decimal EnEuros    => MontoUsd * TasaEur;
    }

    // ============================================================
    //  INTERFAZ GRÁFICA
    // ============================================================
    public class FormCambio : Form
    {
        private TextBox txtMonto, txtTasaHnl, txtTasaEur;
        private Button btnConvertir;
        private Label lblHnl, lblEur;

        public FormCambio()
        {
            Text = "Casa de Cambio - Conversor Multidivisa";
            ClientSize = new Size(420, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            txtMonto   = CrearCampo("Monto en dólares (USD):", 20, "");
            txtTasaHnl = CrearCampo("Tasa: 1 USD = ? HNL:", 60, "24.70");
            txtTasaEur = CrearCampo("Tasa: 1 USD = ? EUR:", 100, "0.92");

            btnConvertir = new Button { Text = "Convertir", Left = 20, Top = 150, Width = 365, Height = 35 };
            btnConvertir.Click += BtnConvertir_Click;
            Controls.Add(btnConvertir);

            lblHnl = new Label
            {
                Left = 20, Top = 205, Width = 365, Height = 30,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), Text = "Lempiras (HNL): -"
            };
            lblEur = new Label
            {
                Left = 20, Top = 245, Width = 365, Height = 30,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), Text = "Euros (EUR): -"
            };
            Controls.AddRange(new Control[] { lblHnl, lblEur });

            AcceptButton = btnConvertir;
        }

        private TextBox CrearCampo(string etiqueta, int top, string valorInicial)
        {
            Controls.Add(new Label { Text = etiqueta, Left = 20, Top = top + 4, Width = 190 });
            var caja = new TextBox { Left = 215, Top = top, Width = 170, Text = valorInicial };
            Controls.Add(caja);
            return caja;
        }

        private static decimal Leer(TextBox caja, string nombre)
        {
            string texto = caja.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
                throw new ArgumentException(nombre + " no es un número válido.");
            return valor;
        }

        private void BtnConvertir_Click(object sender, EventArgs e)
        {
            try
            {
                var c = new Conversor
                {
                    MontoUsd = Leer(txtMonto, "El monto"),
                    TasaHnl  = Leer(txtTasaHnl, "La tasa HNL"),
                    TasaEur  = Leer(txtTasaEur, "La tasa EUR")
                };

                lblHnl.Text = $"Lempiras (HNL): L {c.EnLempiras:N2}";
                lblEur.Text = $"Euros (EUR): € {c.EnEuros:N2}";
            }
            catch (ArgumentException ex)
            {
                lblHnl.Text = "Lempiras (HNL): -";
                lblEur.Text = "Euros (EUR): -";
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            Application.Run(new FormCambio());
        }
    }
}
