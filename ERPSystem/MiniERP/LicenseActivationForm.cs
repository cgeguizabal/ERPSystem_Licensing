using System;
using System.Drawing;
using System.Windows.Forms;
using LicenseCore;

namespace MiniERP
{
    public partial class LicenseActivationForm : Form
    {
        private Label? lblTitle;
        private Label? lblMachineIdLabel;
        private TextBox? txtMachineId;
        private Button? btnCopyMachineId;
        private Label? lblInstructions;
        private Label? lblLicenseKey;
        private TextBox? txtLicenseKey;
        private Button? btnActivate;
        private Button? btnCancel;
        private PictureBox? picIcon;

        public bool LicenseActivated { get; private set; } = false;

        public LicenseActivationForm()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Name = "LicenseActivationForm";
            this.Text = "Activación de Licencia";
            this.ResumeLayout(false);
        }

        private void InitializeCustomControls()
        {
            this.Text = "Activación de Licencia - Mini ERP";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Title
            lblTitle = new Label
            {
                Text = "🔑 Activación de Licencia",
                Location = new Point(20, 20),
                Size = new Size(560, 40),
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Machine ID Section
            lblMachineIdLabel = new Label
            {
                Text = "ID de esta computadora:",
                Location = new Point(20, 80),
                Size = new Size(560, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            txtMachineId = new TextBox
            {
                Text = LicenseManager.GetMachineId(),
                Location = new Point(20, 105),
                Size = new Size(460, 25),
                ReadOnly = true,
                BackColor = Color.LightYellow,
                Font = new Font("Consolas", 9F),
                TextAlign = HorizontalAlignment.Center
            };

            btnCopyMachineId = new Button
            {
                Text = "📋 Copiar",
                Location = new Point(490, 103),
                Size = new Size(90, 27),
                FlatStyle = FlatStyle.Flat
            };
            btnCopyMachineId.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
            btnCopyMachineId.Click += BtnCopyMachineId_Click;

            // Instructions
            lblInstructions = new Label
            {
                Text = "📧 Envíe este ID a su proveedor para obtener su clave de licencia.\n" +
                       "Una vez recibida, ingrésela abajo:",
                Location = new Point(20, 145),
                Size = new Size(560, 40),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DarkSlateGray,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // License Key Section
            lblLicenseKey = new Label
            {
                Text = "Clave de Licencia:",
                Location = new Point(20, 195),
                Size = new Size(560, 20),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            txtLicenseKey = new TextBox
            {
                Location = new Point(20, 220),
                Size = new Size(560, 100),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 8F)
            };

            // Buttons
            btnActivate = new Button
            {
                Text = "✅ Activar Licencia",
                Location = new Point(340, 350),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnActivate.FlatAppearance.BorderSize = 0;
            btnActivate.Click += BtnActivate_Click;

            btnCancel = new Button
            {
                Text = "❌ Cancelar",
                Location = new Point(500, 350),
                Size = new Size(80, 40),
                BackColor = Color.LightGray,
                Font = new Font("Segoe UI", 9F),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            // Add all controls
            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                lblMachineIdLabel, txtMachineId, btnCopyMachineId,
                lblInstructions,
                lblLicenseKey, txtLicenseKey,
                btnActivate, btnCancel
            });
        }

        private void BtnCopyMachineId_Click(object? sender, EventArgs e)
        {
            if (txtMachineId != null)
            {
                Clipboard.SetText(txtMachineId.Text);
                MessageBox.Show(
                    "✓ Machine ID copiado al portapapeles.\n\n" +
                    "Envíe este ID a su proveedor para obtener su licencia.",
                    "ID Copiado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BtnActivate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLicenseKey?.Text))
            {
                MessageBox.Show(
                    "Por favor ingrese una clave de licencia.",
                    "Campo Requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtLicenseKey?.Focus();
                return;
            }

            // Attempt activation
            bool success = LicenseManager.ActivateLicense(
                txtLicenseKey!.Text,
                out LicenseInfo? licenseInfo,
                out string message);

            if (success && licenseInfo != null)
            {
                MessageBox.Show(
                    $"✓ Licencia activada exitosamente!\n\n" +
                    $"Empresa: {licenseInfo.CompanyName}\n" +
                    $"Nivel: {LicenseHelper.GetLevelName(licenseInfo.Level)}\n" +
                    $"Módulos: {string.Join(", ", LicenseHelper.GetModuleNames(licenseInfo.AllowedModules))}\n" +
                    $"Usuarios: {licenseInfo.MaxUsers}\n" +
                    $"Válida hasta: {licenseInfo.ExpirationDate:dd/MM/yyyy}\n" +
                    $"Días restantes: {licenseInfo.DaysRemaining}",
                    "Activación Exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LicenseActivated = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    $"❌ Error al activar la licencia:\n\n{message}",
                    "Error de Activación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}