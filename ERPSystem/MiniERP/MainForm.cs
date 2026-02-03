using System;
using System.Drawing;
using System.Windows.Forms;
using LicenseCore;

namespace MiniERP
{
    public partial class MainForm : Form
    {
        private MenuStrip? menuStrip;
        private ToolStripMenuItem? menuModulos;
        private ToolStripMenuItem? menuFinanzas;
        private ToolStripMenuItem? menuInventario;
        private ToolStripMenuItem? menuAdministracion;
        private ToolStripMenuItem? menuAyuda;
        private ToolStripMenuItem? menuAcercaDe;
        private ToolStripMenuItem? menuLicencia;
        private ToolStripMenuItem? menuDesactivarLicencia;

        private StatusStrip? statusStrip;
        private ToolStripStatusLabel? lblStatus;
        private ToolStripStatusLabel? lblCompany;
        private ToolStripStatusLabel? lblExpiration;

        private Panel? panelMain;
        private Label? lblWelcome;
        private GroupBox? grpLicenseInfo;
        private Label? lblLicenseDetails;
        private GroupBox? grpModules;
        private Button? btnFinanzas;
        private Button? btnInventario;
        private Button? btnAdministracion;

        private LicenseInfo? currentLicense;

        public MainForm()
        {
            InitializeComponent();
            InitializeCustomControls();
            LoadLicenseInfo();
            CheckLicenseExpiration();
        }

        private void InitializeCustomControls()
        {
            this.Text = "Mini ERP System";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            // MenuStrip
            menuStrip = new MenuStrip
            {
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };

            // Módulos Menu
            menuModulos = new ToolStripMenuItem("📊 Módulos");

            menuFinanzas = new ToolStripMenuItem("💰 Finanzas");
            menuFinanzas.Click += MenuFinanzas_Click;

            menuInventario = new ToolStripMenuItem("📦 Inventario");
            menuInventario.Click += MenuInventario_Click;

            menuAdministracion = new ToolStripMenuItem("⚙️ Administración");
            menuAdministracion.Click += MenuAdministracion_Click;

            menuModulos.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuFinanzas,
                menuInventario,
                menuAdministracion
            });

            // Ayuda Menu
            menuAyuda = new ToolStripMenuItem("❓ Ayuda");

            menuAcercaDe = new ToolStripMenuItem("Acerca de");
            menuAcercaDe.Click += (s, e) => MessageBox.Show(
                "Mini ERP System v1.0\n\n" +
                "Sistema de gestión empresarial\n" +
                "© 2026 - Todos los derechos reservados",
                "Acerca de",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            menuLicencia = new ToolStripMenuItem("Ver Licencia");
            menuLicencia.Click += MenuLicencia_Click;

            menuDesactivarLicencia = new ToolStripMenuItem("Desactivar Licencia");
            menuDesactivarLicencia.Click += MenuDesactivarLicencia_Click;

            menuAyuda.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuAcercaDe,
                new ToolStripSeparator(),
                menuLicencia,
                menuDesactivarLicencia
            });

            menuStrip.Items.AddRange(new ToolStripItem[] { menuModulos, menuAyuda });

            // StatusStrip
            statusStrip = new StatusStrip
            {
                BackColor = Color.FromArgb(240, 240, 240)
            };

            lblStatus = new ToolStripStatusLabel
            {
                Text = "✓ Sistema iniciado",
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblCompany = new ToolStripStatusLabel
            {
                Text = "Empresa: -",
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };

            lblExpiration = new ToolStripStatusLabel
            {
                Text = "Expira: -",
                BorderSides = ToolStripStatusLabelBorderSides.Left
            };

            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblCompany, lblExpiration });

            // Main Panel
            panelMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(20)
            };

            // Welcome Label
            lblWelcome = new Label
            {
                Text = "Bienvenido al Mini ERP System",
                Location = new Point(20, 20),
                Size = new Size(800, 50),
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215)
            };

            // License Info GroupBox
            grpLicenseInfo = new GroupBox
            {
                Text = "Información de Licencia",
                Location = new Point(20, 90),
                Size = new Size(500, 200),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            lblLicenseDetails = new Label
            {
                Location = new Point(15, 30),
                Size = new Size(470, 160),
                Font = new Font("Segoe UI", 9F),
                Text = "Cargando información de licencia..."
            };

            grpLicenseInfo.Controls.Add(lblLicenseDetails);

            // Modules GroupBox
            grpModules = new GroupBox
            {
                Text = "Acceso Rápido a Módulos",
                Location = new Point(540, 90),
                Size = new Size(400, 200),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            btnFinanzas = new Button
            {
                Text = "💰 Finanzas",
                Location = new Point(20, 40),
                Size = new Size(360, 40),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnFinanzas.FlatAppearance.BorderSize = 0;
            btnFinanzas.Click += MenuFinanzas_Click;

            btnInventario = new Button
            {
                Text = "📦 Inventario",
                Location = new Point(20, 90),
                Size = new Size(360, 40),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnInventario.FlatAppearance.BorderSize = 0;
            btnInventario.Click += MenuInventario_Click;

            btnAdministracion = new Button
            {
                Text = "⚙️ Administración",
                Location = new Point(20, 140),
                Size = new Size(360, 40),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAdministracion.FlatAppearance.BorderSize = 0;
            btnAdministracion.Click += MenuAdministracion_Click;

            grpModules.Controls.AddRange(new Control[] { btnFinanzas, btnInventario, btnAdministracion });

            panelMain.Controls.AddRange(new Control[] { lblWelcome, grpLicenseInfo, grpModules });

            // Add all to form
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(panelMain);
            this.Controls.Add(statusStrip);
            this.Controls.Add(menuStrip);
        }

        private void LoadLicenseInfo()
        {
            currentLicense = LicenseManager.GetCurrentLicense();

            if (currentLicense != null)
            {
                var modules = LicenseHelper.GetModuleNames(currentLicense.AllowedModules);

                if (lblLicenseDetails != null)
                {
                    lblLicenseDetails.Text =
                        $"Empresa: {currentLicense.CompanyName}\n" +
                        $"Email: {currentLicense.ContactEmail}\n" +
                        $"Nivel: {LicenseHelper.GetLevelName(currentLicense.Level)}\n" +
                        $"Módulos Permitidos: {string.Join(", ", modules)}\n" +
                        $"Usuarios Máximos: {currentLicense.MaxUsers}\n" +
                        $"Fecha de Emisión: {currentLicense.IssueDate:dd/MM/yyyy}\n" +
                        $"Fecha de Expiración: {currentLicense.ExpirationDate:dd/MM/yyyy}\n" +
                        $"Estado: {(currentLicense.IsActive ? "✅ ACTIVA" : "❌ EXPIRADA")}\n" +
                        $"Días Restantes: {currentLicense.DaysRemaining}";
                }

                if (lblCompany != null)
                    lblCompany.Text = $"Empresa: {currentLicense.CompanyName}";

                if (lblExpiration != null)
                    lblExpiration.Text = $"Expira: {currentLicense.ExpirationDate:dd/MM/yyyy} ({currentLicense.DaysRemaining} días)";

                UpdateModuleAccess();
            }
        }

        private void UpdateModuleAccess()
        {
            if (currentLicense == null) return;

            bool finanzasAllowed = LicenseManager.IsModuleAllowed(ERPModule.Finanzas);
            bool inventarioAllowed = LicenseManager.IsModuleAllowed(ERPModule.Inventario);
            bool adminAllowed = LicenseManager.IsModuleAllowed(ERPModule.Administracion);

            if (menuFinanzas != null) menuFinanzas.Enabled = finanzasAllowed;
            if (menuInventario != null) menuInventario.Enabled = inventarioAllowed;
            if (menuAdministracion != null) menuAdministracion.Enabled = adminAllowed;

            if (btnFinanzas != null)
            {
                btnFinanzas.Enabled = finanzasAllowed;
                btnFinanzas.BackColor = finanzasAllowed ? Color.FromArgb(76, 175, 80) : Color.Gray;
            }

            if (btnInventario != null)
            {
                btnInventario.Enabled = inventarioAllowed;
                btnInventario.BackColor = inventarioAllowed ? Color.FromArgb(33, 150, 243) : Color.Gray;
            }

            if (btnAdministracion != null)
            {
                btnAdministracion.Enabled = adminAllowed;
                btnAdministracion.BackColor = adminAllowed ? Color.FromArgb(255, 152, 0) : Color.Gray;
            }
        }

        private void CheckLicenseExpiration()
        {
            if (LicenseManager.IsLicenseExpiringSoon(out int daysRemaining))
            {
                MessageBox.Show(
                    $"⚠️ ATENCIÓN\n\n" +
                    $"Su licencia expirará en {daysRemaining} días.\n" +
                    $"Por favor contacte a su proveedor para renovarla.",
                    "Licencia Próxima a Expirar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void MenuFinanzas_Click(object? sender, EventArgs e)
        {
            if (!LicenseManager.IsModuleAllowed(ERPModule.Finanzas))
            {
                ShowModuleNotAllowed("Finanzas");
                return;
            }

            var finanzasForm = new FinanzasForm();
            finanzasForm.ShowDialog();
        }

        private void MenuInventario_Click(object? sender, EventArgs e)
        {
            if (!LicenseManager.IsModuleAllowed(ERPModule.Inventario))
            {
                ShowModuleNotAllowed("Inventario");
                return;
            }

            var inventarioForm = new InventarioForm();
            inventarioForm.ShowDialog();
        }

        private void MenuAdministracion_Click(object? sender, EventArgs e)
        {
            if (!LicenseManager.IsModuleAllowed(ERPModule.Administracion))
            {
                ShowModuleNotAllowed("Administración");
                return;
            }

            var adminForm = new AdministracionForm();
            adminForm.ShowDialog();
        }

        private void ShowModuleNotAllowed(string moduleName)
        {
            MessageBox.Show(
                $"❌ Acceso Denegado\n\n" +
                $"El módulo de {moduleName} no está incluido en su licencia actual.\n\n" +
                $"Contacte a su proveedor para actualizar su licencia.",
                "Módulo No Permitido",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void MenuLicencia_Click(object? sender, EventArgs e)
        {
            var license = LicenseManager.GetCurrentLicense();
            if (license != null)
            {
                var modules = LicenseHelper.GetModuleNames(license.AllowedModules);
                MessageBox.Show(
                    $"INFORMACIÓN DE LICENCIA\n\n" +
                    $"Empresa: {license.CompanyName}\n" +
                    $"Email: {license.ContactEmail}\n" +
                    $"Nivel: {LicenseHelper.GetLevelName(license.Level)}\n" +
                    $"Módulos: {string.Join(", ", modules)}\n" +
                    $"Usuarios Máx: {license.MaxUsers}\n" +
                    $"Emisión: {license.IssueDate:dd/MM/yyyy}\n" +
                    $"Expiración: {license.ExpirationDate:dd/MM/yyyy}\n" +
                    $"Días Restantes: {license.DaysRemaining}\n" +
                    $"Estado: {(license.IsActive ? "ACTIVA" : "EXPIRADA")}",
                    "Licencia Actual",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MenuDesactivarLicencia_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "¿Está seguro que desea desactivar la licencia?\n\n" +
                "El sistema se cerrará y deberá activar una nueva licencia.",
                "Confirmar Desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (LicenseManager.DeactivateLicense())
                {
                    MessageBox.Show(
                        "Licencia desactivada correctamente.\n" +
                        "El sistema se cerrará.",
                        "Licencia Desactivada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Application.Exit();
                }
            }
        }
    }
}