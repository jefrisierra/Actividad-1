using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CostoCombustible
{
    // ============================================================
    //  CLASE DE NEGOCIO
    // ============================================================
    public class Viaje
    {
        private decimal _distanciaKm;
        private decimal _rendimientoKmL;
        private decimal _precioLitro;
        private decimal _porcentajeGanancia;

        public decimal DistanciaKm
        {
            get => _distanciaKm;
            set
            {
                if (value <= 0) throw new ArgumentException("La distancia debe ser mayor que cero.");
                _distanciaKm = value;
            }
        }

        public decimal RendimientoKmL
        {
            get => _rendimientoKmL;
            set
            {
                if (value <= 0) throw new ArgumentException("El rendimiento debe ser mayor que cero (evita dividir entre cero).");
                _rendimientoKmL = value;
            }
        }

        public decimal PrecioLitro
        {
            get => _precioLitro;
            set
            {
                if (value <= 0) throw new ArgumentException("El precio por litro debe ser mayor que cero.");
                _precioLitro = value;
            }
        }

        public decimal PorcentajeGanancia
        {
            get => _porcentajeGanancia;
            set
            {
                if (value < 0) throw new ArgumentException("El porcentaje de ganancia no puede ser negativo.");
                _porcentajeGanancia = value;
            }
        }

        public decimal LitrosConsumidos => DistanciaKm / RendimientoKmL;
        public decimal CostoCombustible => LitrosConsumidos * PrecioLitro;
        public decimal MontoGanancia    => CostoCombustible * (PorcentajeGanancia / 100m);
        public decimal TotalEnvio       => CostoCombustible + MontoGanancia;
    }

    // ============================================================
    //  INTERFAZ GRÁFICA
    // ============================================================
    public class FormCombustible : Form
    {
        private TextBox txtDistancia, txtRendimiento, txtPrecio, txtGanancia;
        private Button btnCalcular;
        private TextBox txtResultado;

        public FormCombustible()
        {
            Text = "Rendimiento y Costo de Combustible";
            ClientSize = new Size(440, 430);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            txtDistancia   = CrearCampo("Distancia total (km):", 15);
            txtRendimiento = CrearCampo("Rendimiento (km por litro):", 55);
            txtPrecio      = CrearCampo("Precio por litro (L):", 95);
            txtGanancia    = CrearCampo("Porcentaje de ganancia (%):", 135);

            btnCalcular = new Button { Text = "Calcular", Left = 20, Top = 180, Width = 395, Height = 35 };
            btnCalcular.Click += BtnCalcular_Click;
            Controls.Add(btnCalcular);

            txtResultado = new TextBox
            {
                Left = 20, Top = 230, Width = 395, Height = 180,
                Multiline = true, ReadOnly = true,
                Font = new Font("Consolas", 10), BackColor = Color.White
            };
            Controls.Add(txtResultado);

            AcceptButton = btnCalcular;
        }

        private TextBox CrearCampo(string etiqueta, int top)
        {
            Controls.Add(new Label { Text = etiqueta, Left = 20, Top = top + 4, Width = 190 });
            var caja = new TextBox { Left = 215, Top = top, Width = 200 };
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

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                var viaje = new Viaje
                {
                    DistanciaKm        = Leer(txtDistancia, "La distancia"),
                    RendimientoKmL     = Leer(txtRendimiento, "El rendimiento"),
                    PrecioLitro        = Leer(txtPrecio, "El precio por litro"),
                    PorcentajeGanancia = Leer(txtGanancia, "El porcentaje de ganancia")
                };

                txtResultado.Text =
                    "===== PRESUPUESTO DEL VIAJE =====\r\n\r\n" +
                    $"Litros a consumir:   {viaje.LitrosConsumidos:N2} L\r\n" +
                    $"Costo combustible:   L {viaje.CostoCombustible:N2}\r\n" +
                    $"Ganancia ({viaje.PorcentajeGanancia:N2}%):  L {viaje.MontoGanancia:N2}\r\n" +
                    "---------------------------------\r\n" +
                    $"TOTAL DEL ENVÍO:     L {viaje.TotalEnvio:N2}";
            }
            catch (ArgumentException ex)
            {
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
            Application.Run(new FormCombustible());
        }
    }
}
