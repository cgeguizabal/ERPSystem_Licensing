using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniERP
{
    public partial class FinanzasForm : Form
    {
        public FinanzasForm()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            this.Text = "💰 Módulo de Finanzas";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "💰 MÓDULO DE FINANZAS",
                Location = new Point(20, 20),
                Size = new Size(760, 50),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var grpCuentas = new GroupBox
            {
                Text = "Cuentas Bancarias",
                Location = new Point(20, 90),
                Size = new Size(360, 200),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var lstCuentas = new ListBox
            {
                Location = new Point(15, 30),
                Size = new Size(330, 150),
                Font = new Font("Segoe UI", 9F)
            };
            lstCuentas.Items.AddRange(new object[]
            {
                "💳 Cuenta Corriente - $125,450.00",
                "💰 Cuenta de Ahorros - $85,230.50",
                "💵 Caja Chica - $5,000.00",
                "🏦 Inversiones - $250,000.00"
            });

            grpCuentas.Controls.Add(lstCuentas);

            var grpTransacciones = new GroupBox
            {
                Text = "Últimas Transacciones",
                Location = new Point(400, 90),
                Size = new Size(380, 200),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var lstTransacciones = new ListBox
            {
                Location = new Point(15, 30),
                Size = new Size(350, 150),
                Font = new Font("Segoe UI", 9F)
            };
            lstTransacciones.Items.AddRange(new object[]
            {
                "✅ Ingreso: $15,000 - Venta Cliente ABC",
                "❌ Egreso: $3,200 - Pago Proveedor XYZ",
                "✅ Ingreso: $8,500 - Cobro Factura #123",
                "❌ Egreso: $1,850 - Servicios Generales",
                "✅ Ingreso: $22,400 - Venta Cliente DEF"
            });

            grpTransacciones.Controls.Add(lstTransacciones);

            var grpResumen = new GroupBox
            {
                Text = "Resumen Financiero",
                Location = new Point(20, 310),
                Size = new Size(760, 200),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var lblResumen = new Label
            {
                Location = new Point(20, 30),
                Size = new Size(720, 150),
                Font = new Font("Consolas", 11F),
                Text =
                    "═════════════════════════════════════════════════\n" +
                    "  Total Ingresos (Mes):        $  245,800.00\n" +
                    "  Total Egresos (Mes):         $   89,450.00\n" +
                    "  ────────────────────────────────────────────\n" +
                    "  Balance Neto:                $  156,350.00\n" +
                    "  Balance Total Cuentas:       $  465,680.50\n" +
                    "═════════════════════════════════════════════════"
            };

            grpResumen.Controls.Add(lblResumen);

            var btnClose = new Button
            {
                Text = "Cerrar",
                Location = new Point(680, 530),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 10F),
                DialogResult = DialogResult.OK
            };

            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                grpCuentas,
                grpTransacciones,
                grpResumen,
                btnClose
            });
        }
    }
}