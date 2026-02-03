using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniERP
{
    public partial class InventarioForm : Form
    {
        public InventarioForm()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            this.Text = "📦 Módulo de Inventario";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "📦 MÓDULO DE INVENTARIO",
                Location = new Point(20, 20),
                Size = new Size(860, 50),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var grpProductos = new GroupBox
            {
                Text = "Productos en Stock",
                Location = new Point(20, 90),
                Size = new Size(860, 350),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var dgvProductos = new DataGridView
            {
                Location = new Point(15, 30),
                Size = new Size(830, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgvProductos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Código", Name = "Codigo" },
                new DataGridViewTextBoxColumn { HeaderText = "Producto", Name = "Producto" },
                new DataGridViewTextBoxColumn { HeaderText = "Categoría", Name = "Categoria" },
                new DataGridViewTextBoxColumn { HeaderText = "Stock", Name = "Stock" },
                new DataGridViewTextBoxColumn { HeaderText = "Precio Unit.", Name = "Precio" },
                new DataGridViewTextBoxColumn { HeaderText = "Valor Total", Name = "Total" }
            });

            dgvProductos.Rows.Add("P001", "Laptop Dell Inspiron 15", "Electrónica", "25", "$850.00", "$21,250.00");
            dgvProductos.Rows.Add("P002", "Mouse Logitech MX Master", "Accesorios", "150", "$45.00", "$6,750.00");
            dgvProductos.Rows.Add("P003", "Teclado Mecánico RGB", "Accesorios", "80", "$75.00", "$6,000.00");
            dgvProductos.Rows.Add("P004", "Monitor LG 27 UltraWide", "Electrónica", "35", "$420.00", "$14,700.00");
            dgvProductos.Rows.Add("P005", "Silla Ergonómica Office", "Muebles", "60", "$280.00", "$16,800.00");
            dgvProductos.Rows.Add("P006", "Escritorio Ejecutivo", "Muebles", "40", "$550.00", "$22,000.00");
            dgvProductos.Rows.Add("P007", "Impresora HP LaserJet", "Electrónica", "18", "$320.00", "$5,760.00");

            grpProductos.Controls.Add(dgvProductos);

            var grpResumen = new GroupBox
            {
                Text = "Resumen de Inventario",
                Location = new Point(20, 460),
                Size = new Size(860, 80),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var lblResumen = new Label
            {
                Location = new Point(20, 25),
                Size = new Size(820, 40),
                Font = new Font("Segoe UI", 11F),
                Text = "Total Productos: 7     |     Total Items en Stock: 408     |     Valor Total Inventario: $93,260.00"
            };

            grpResumen.Controls.Add(lblResumen);

            var btnClose = new Button
            {
                Text = "Cerrar",
                Location = new Point(780, 555),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 10F),
                DialogResult = DialogResult.OK
            };

            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                grpProductos,
                grpResumen,
                btnClose
            });
        }
    }
}