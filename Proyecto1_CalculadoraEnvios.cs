using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CalculadoraEnvios
{
    // ============================================================
    //  CLASE DE NEGOCIO (encapsulamiento): valida y calcula
    // ============================================================
    public class Paquete
    {
        // Constantes del negocio (se pueden ajustar a las tarifas reales)
        public const double FactorVolumetrico = 5000.0; // estándar de la industria
        public const double TarifaPorKg = 25.00;        // Lempiras por kg
        public const double RecargoPorKm = 0.50;        // Lempiras por km

        // Campos privados: nadie fuera de la clase los toca directamente
        private double _peso;
        private double _largo;
        private double _ancho;
        private double _alto;
        private double _distancia;

        // Propiedades públicas: el "set" valida antes de guardar
        public double Peso      { get => _peso;      set => _peso      = Validar(value, "El peso"); }
        public double Largo     { get => _largo;     set => _largo     = Validar(value, "El largo"); }
        public double Ancho     { get => _ancho;     set => _ancho     = Validar(value, "El ancho"); }
        public double Alto      { get => _alto;      set => _alto      = Validar(value, "El alto"); }
        public double Distancia { get => _distancia; set => _distancia = Validar(value, "La distancia"); }

        // Regla de encapsulamiento: nada en cero ni negativo
        private static double Validar(double valor, string nombre)
        {
            if (double.IsNaN(valor) || double.IsInfinity(valor) || valor <= 0)
                throw new ArgumentException(nombre + " debe ser mayor que cero.");
            return valor;
        }

        // Propiedades calculadas (solo lectura)
        public double PesoVolumetrico   => (Largo * Ancho * Alto) / FactorVolumetrico;
        public double PesoCobrable      => Math.Max(Peso, PesoVolumetrico);
        public double CostoPorPeso      => PesoCobrable * TarifaPorKg;
        public double CostoPorDistancia => Distancia * RecargoPorKm;
        public double CostoTotal        => CostoPorPeso + CostoPorDistancia;
    }

    // ============================================================
    //  INTERFAZ GRÁFICA
    // ============================================================
    public class FormEnvios : Form
    {
        private TextBox txtPeso, txtLargo, txtAncho, txtAlto, txtDistancia;
        private Button btnCalcular, btnLimpiar;
        private TextBox txtResultado;

        public FormEnvios()
        {
            Text = "Calculadora de Envíos y Paquetería";
            ClientSize = new Size(440, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            txtPeso      = CrearCampo("Peso físico (kg):", 15);
            txtLargo     = CrearCampo("Largo (cm):", 55);
            txtAncho     = CrearCampo("Ancho (cm):", 95);
            txtAlto      = CrearCampo("Alto (cm):", 135);
            txtDistancia = CrearCampo("Distancia de entrega (km):", 175);

            btnCalcular = new Button { Text = "Calcular", Left = 20, Top = 220, Width = 190, Height = 35 };
            btnLimpiar  = new Button { Text = "Limpiar",  Left = 225, Top = 220, Width = 190, Height = 35 };
            btnCalcular.Click += BtnCalcular_Click;
            btnLimpiar.Click  += BtnLimpiar_Click;

            txtResultado = new TextBox
            {
                Left = 20, Top = 270, Width = 395, Height = 230,
                Multiline = true, ReadOnly = true,
                Font = new Font("Consolas", 10),
                BackColor = Color.White
            };

            Controls.AddRange(new Control[] { btnCalcular, btnLimpiar, txtResultado });
            AcceptButton = btnCalcular; // Enter = Calcular
        }

        // Crea una etiqueta + caja de texto y devuelve la caja
        private TextBox CrearCampo(string etiqueta, int top)
        {
            Controls.Add(new Label { Text = etiqueta, Left = 20, Top = top + 4, Width = 190 });
            var caja = new TextBox { Left = 215, Top = top, Width = 200 };
            Controls.Add(caja);
            return caja;
        }

        // Convierte el texto a número (acepta coma o punto decimal)
        private static double Leer(TextBox caja, string nombre)
        {
            string texto = caja.Text.Trim().Replace(',', '.');
            if (!double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
                throw new ArgumentException(nombre + " no es un número válido.");
            return valor;
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                var paquete = new Paquete
                {
                    Peso      = Leer(txtPeso, "El peso"),
                    Largo     = Leer(txtLargo, "El largo"),
                    Ancho     = Leer(txtAncho, "El ancho"),
                    Alto      = Leer(txtAlto, "El alto"),
                    Distancia = Leer(txtDistancia, "La distancia")
                };

                string baseCalculo = paquete.Peso >= paquete.PesoVolumetrico ? "Peso físico" : "Peso volumétrico";

                txtResultado.Text =
                    "===== COTIZACIÓN DE ENVÍO =====\r\n\r\n" +
                    $"Peso físico:        {paquete.Peso:N2} kg\r\n" +
                    $"Peso volumétrico:   {paquete.PesoVolumetrico:N2} kg\r\n" +
                    $"Base de cálculo:    {baseCalculo}\r\n" +
                    $"Peso a cobrar:      {paquete.PesoCobrable:N2} kg\r\n\r\n" +
                    $"Costo por peso:     L {paquete.CostoPorPeso:N2}\r\n" +
                    $"Recargo distancia:  L {paquete.CostoPorDistancia:N2}\r\n" +
                    "-------------------------------\r\n" +
                    $"TOTAL A PAGAR:      L {paquete.CostoTotal:N2}";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            foreach (var caja in new[] { txtPeso, txtLargo, txtAncho, txtAlto, txtDistancia })
                caja.Clear();
            txtResultado.Clear();
            txtPeso.Focus();
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormEnvios());
        }
    }
}
