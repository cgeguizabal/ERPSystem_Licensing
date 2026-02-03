using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniERP
{
    public partial class AdministracionForm : Form
    {
        public AdministracionForm()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            this.Text = "⚙️ Módulo de Administración";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            var lblTitle = new Label
            {
                Text = "⚙️ MÓDULO DE ADMINISTRACIÓN",
                Location = new Point(20, 20),
                Size = new Size(760, 50),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 152, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var grpUsuarios = new GroupBox
            {
                Text = "Usuarios del Sistema",
                Location = new Point(20, 90),
                Size = new Size(360, 300),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var dgvUsuarios = new DataGridView
            {
                Location = new Point(15, 30),
                Size = new Size(330, 250),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgvUsuarios.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { HeaderText = "Usuario", Name = "Usuario" },
                new DataGridViewTextBoxColumn { HeaderText = "Rol", Name = "Rol" },
                new DataGridViewTextBoxColumn { HeaderText = "Estado", Name = "Estado" }
            });

            dgvUsuarios.Rows.Add("admin", "Administrador", "✅ Activo");
            dgvUsuarios.Rows.Add("jperez", "Contador", "✅ Activo");
            dgvUsuarios.Rows.Add("mlopez", "Vendedor", "✅ Activo");
            dgvUsuarios.Rows.Add("agarcia", "Almacenista", "❌ Inactivo");

            grpUsuarios.Controls.Add(dgvUsuarios);

            var grpConfig = new GroupBox
            {
                Text = "Configuración del Sistema",
                Location = new Point(400, 90),
                Size = new Size(380, 300),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var chkBackupAuto = new CheckBox
            {
                Text = "Respaldo Automático Diario",
                Location = new Point(20, 35),
                Size = new Size(300, 25),
                Checked = true
            };

            var chkNotificaciones = new CheckBox
            {
                Text = "Notificaciones por Email",
                Location = new Point(20, 70),
                Size = new Size(300, 25),
                Checked = true
            };

            var chkAuditoria = new CheckBox
            {
                Text = "Registro de Auditoría",
                Location = new Point(20, 105),
                Size = new Size(300, 25),
                Checked = true
            };

            var lblEmpresa = new Label
            {
                Text = "Nombre de Empresa:",
                Location = new Point(20, 150),
                Size = new Size(150, 25)
            };

            var txtEmpresa = new TextBox
            {
                Text = LicenseManager.GetCurrentLicense()?.CompanyName ?? "Sin Licencia",
                Location = new Point(20, 175),
                Size = new Size(340, 25),
                ReadOnly = true
            };

            var lblRuta = new Label
            {
                Text = "Ruta de Respaldos:",
                Location = new Point(20, 210),
                Size = new Size(150, 25)
            };

            var txtRuta = new TextBox
            {
                Text = @"C:\Respaldos\MiniERP\",
                Location = new Point(20, 235),
                Size = new Size(340, 25)
            };

            grpConfig.Controls.AddRange(new Control[]
            {
                chkBackupAuto, chkNotificaciones, chkAuditoria,
                lblEmpresa, txtEmpresa,
                lblRuta, txtRuta
            });

            var grpLogs = new GroupBox
            {
                Text = "Registro de Actividades",
                Location = new Point(20, 410),
                Size = new Size(760, 130),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            var lstLogs = new ListBox
            {
                Location = new Point(15, 25),
                Size = new Size(730, 90),
                Font = new Font("Consolas", 8F)
            };
            lstLogs.Items.AddRange(new object[]
            {
                "[2026-02-02 15:30:15] Usuario 'admin' inició sesión",
                "[2026-02-02 15:28:42] Sistema iniciado correctamente",
                "[2026-02-02 14:55:10] Respaldo automático completado",
                "[2026-02-02 14:20:33] Usuario 'jperez' accedió al módulo de Finanzas"
            });

            grpLogs.Controls.Add(lstLogs);

            var btnClose = new Button
            {
                Text = "Cerrar",
                Location = new Point(680, 555),
                Size = new Size(100, 35),
                Font = new Font("Segoe UI", 10F),
                DialogResult = DialogResult.OK
            };

            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                grpUsuarios,
                grpConfig,
                grpLogs,
                btnClose
            });
        }
    }
}