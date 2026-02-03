using System;
using System.Drawing;
using System.Windows.Forms;
using LicenseCore;

namespace LicenseGeneratorUI
{
    public partial class Form1 : Form
    {
        private TabControl? tabControl;
        private TabPage? tabGenerator;
        private TabPage? tabHistory;

        // Generator Tab Controls
        private TextBox? txtMachineId;
        private TextBox? txtCompanyName;
        private TextBox? txtContactEmail;
        private ComboBox? cboLicenseLevel;
        private CheckBox? chkFinanzas;
        private CheckBox? chkInventario;
        private CheckBox? chkAdministracion;
        private NumericUpDown? numMaxUsers;
        private NumericUpDown? numDays;
        private DateTimePicker? dtpExpiration;
        private TextBox? txtNotes;
        private TextBox? txtGeneratedKey;
        private Button? btnGenerate;
        private Button? btnCopyKey;
        private Label? lblStats;

        // History Tab Controls
        private DataGridView? dgvHistory;
        private TextBox? txtSearch;
        private Button? btnSearch;
        private Button? btnRefresh;
        private Button? btnViewDetails;
        private Label? lblHistoryStats;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomControls();
            LoadData();
        }

        private void InitializeCustomControls()
        {
            this.Text = "🔑 License Generator - Mini ERP System";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // TabControl
            tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size = new Size(970, 650),
                Font = new Font("Segoe UI", 10F)
            };

            // Tab 1: Generator
            tabGenerator = new TabPage("Generar Licencia");
            tabHistory = new TabPage("Historial");

            tabControl.TabPages.Add(tabGenerator);
            tabControl.TabPages.Add(tabHistory);

            InitializeGeneratorTab();
            InitializeHistoryTab();

            this.Controls.Add(tabControl);
        }

        private void InitializeGeneratorTab()
        {
            if (tabGenerator == null) return;

            int leftCol = 20;
            int rightCol = 250;
            int y = 20;
            int rowHeight = 35;

            // Machine ID
            var lblMachineId = new Label
            {
                Text = "Machine ID del Cliente:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            txtMachineId = new TextBox
            {
                Location = new Point(rightCol, y),
                Size = new Size(400, 23),
                Font = new Font("Consolas", 9F)
            };
            var btnPasteMachineId = new Button
            {
                Text = "Pegar",
                Location = new Point(660, y),
                Size = new Size(70, 23)
            };
            btnPasteMachineId.Click += (s, e) =>
            {
                if (txtMachineId != null && Clipboard.ContainsText())
                    txtMachineId.Text = Clipboard.GetText().Trim();
            };

            y += rowHeight;

            // Company Name
            var lblCompany = new Label
            {
                Text = "Nombre de la Empresa:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            txtCompanyName = new TextBox
            {
                Location = new Point(rightCol, y),
                Size = new Size(400, 23)
            };

            y += rowHeight;

            // Contact Email
            var lblEmail = new Label
            {
                Text = "Email de Contacto:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23)
            };
            txtContactEmail = new TextBox
            {
                Location = new Point(rightCol, y),
                Size = new Size(400, 23)
            };

            y += rowHeight;

            // License Level
            var lblLevel = new Label
            {
                Text = "Nivel de Licencia:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            cboLicenseLevel = new ComboBox
            {
                Location = new Point(rightCol, y),
                Size = new Size(200, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboLicenseLevel.Items.AddRange(new object[]
            {
                "Trial (Prueba)",
                "Basic",
                "Professional",
                "Enterprise"
            });
            cboLicenseLevel.SelectedIndex = 0;
            cboLicenseLevel.SelectedIndexChanged += CboLicenseLevel_SelectedIndexChanged;

            y += rowHeight + 10;

            // Modules
            var lblModules = new Label
            {
                Text = "Módulos Permitidos:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            chkFinanzas = new CheckBox
            {
                Text = "💰 Finanzas",
                Location = new Point(rightCol, y),
                Size = new Size(120, 23),
                Checked = true
            };
            chkInventario = new CheckBox
            {
                Text = "📦 Inventario",
                Location = new Point(rightCol + 130, y),
                Size = new Size(120, 23)
            };
            chkAdministracion = new CheckBox
            {
                Text = "⚙️ Administración",
                Location = new Point(rightCol + 260, y),
                Size = new Size(150, 23)
            };

            y += rowHeight;

            // Max Users
            var lblMaxUsers = new Label
            {
                Text = "Usuarios Máximos:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23)
            };
            numMaxUsers = new NumericUpDown
            {
                Location = new Point(rightCol, y),
                Size = new Size(100, 23),
                Minimum = 1,
                Maximum = 9999,
                Value = 5
            };

            y += rowHeight;

            // Expiration
            var lblExpiration = new Label
            {
                Text = "Expiración:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            var lblDays = new Label
            {
                Text = "Días:",
                Location = new Point(rightCol, y),
                Size = new Size(40, 23)
            };
            numDays = new NumericUpDown
            {
                Location = new Point(rightCol + 45, y),
                Size = new Size(80, 23),
                Minimum = 1,
                Maximum = 3650,
                Value = 365
            };
            numDays.ValueChanged += (s, e) =>
            {
                if (dtpExpiration != null && numDays != null)
                    dtpExpiration.Value = DateTime.Now.AddDays((double)numDays.Value);
            };

            var lblOr = new Label
            {
                Text = "o Fecha:",
                Location = new Point(rightCol + 135, y),
                Size = new Size(60, 23)
            };
            dtpExpiration = new DateTimePicker
            {
                Location = new Point(rightCol + 200, y),
                Size = new Size(200, 23),
                Value = DateTime.Now.AddYears(1)
            };
            dtpExpiration.ValueChanged += (s, e) =>
            {
                if (dtpExpiration != null && numDays != null)
                    numDays.Value = (int)(dtpExpiration.Value - DateTime.Now).TotalDays;
            };

            y += rowHeight + 10;

            // Notes
            var lblNotes = new Label
            {
                Text = "Notas:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23)
            };
            txtNotes = new TextBox
            {
                Location = new Point(rightCol, y),
                Size = new Size(400, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            y += 70;

            // Generate Button
            btnGenerate = new Button
            {
                Text = "🔑 Generar Licencia",
                Location = new Point(rightCol, y),
                Size = new Size(200, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += BtnGenerate_Click;

            y += 50;

            // Generated Key
            var lblGeneratedKey = new Label
            {
                Text = "Clave Generada:",
                Location = new Point(leftCol, y),
                Size = new Size(220, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            txtGeneratedKey = new TextBox
            {
                Location = new Point(rightCol, y),
                Size = new Size(400, 80),
                Multiline = true,
                ReadOnly = true,
                BackColor = Color.LightYellow,
                Font = new Font("Consolas", 8F),
                ScrollBars = ScrollBars.Vertical
            };
            btnCopyKey = new Button
            {
                Text = "Copiar",
                Location = new Point(660, y),
                Size = new Size(70, 23),
                Enabled = false
            };
            btnCopyKey.Click += (s, e) =>
            {
                if (txtGeneratedKey != null && !string.IsNullOrEmpty(txtGeneratedKey.Text))
                {
                    Clipboard.SetText(txtGeneratedKey.Text);
                    MessageBox.Show("Licencia copiada al portapapeles", "Copiado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            y += 90;

            // Stats
            lblStats = new Label
            {
                Location = new Point(leftCol, y),
                Size = new Size(700, 40),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DarkBlue
            };

            // Add all controls
            tabGenerator.Controls.AddRange(new Control[]
            {
                lblMachineId, txtMachineId, btnPasteMachineId,
                lblCompany, txtCompanyName,
                lblEmail, txtContactEmail,
                lblLevel, cboLicenseLevel,
                lblModules, chkFinanzas, chkInventario, chkAdministracion,
                lblMaxUsers, numMaxUsers,
                lblExpiration, lblDays, numDays, lblOr, dtpExpiration,
                lblNotes, txtNotes,
                btnGenerate,
                lblGeneratedKey, txtGeneratedKey, btnCopyKey,
                lblStats!
            });
        }

        private void InitializeHistoryTab()
        {
            if (tabHistory == null) return;

            // Search controls
            var lblSearch = new Label
            {
                Text = "Buscar por empresa:",
                Location = new Point(20, 20),
                Size = new Size(150, 23)
            };

            txtSearch = new TextBox
            {
                Location = new Point(170, 20),
                Size = new Size(300, 23)
            };

            btnSearch = new Button
            {
                Text = "🔍 Buscar",
                Location = new Point(480, 18),
                Size = new Size(90, 27)
            };
            btnSearch.Click += BtnSearch_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Actualizar",
                Location = new Point(580, 18),
                Size = new Size(100, 27)
            };
            btnRefresh.Click += (s, e) => LoadHistoryData();

            // Stats
            lblHistoryStats = new Label
            {
                Location = new Point(20, 55),
                Size = new Size(900, 23),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            // DataGridView
            dgvHistory = new DataGridView
            {
                Location = new Point(20, 85),
                Size = new Size(920, 480),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };

            // Buttons
            btnViewDetails = new Button
            {
                Text = "👁️ Ver Detalles",
                Location = new Point(20, 575),
                Size = new Size(120, 30)
            };
            btnViewDetails.Click += BtnViewDetails_Click;

            tabHistory.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch, btnRefresh,
                lblHistoryStats!,
                dgvHistory,
                btnViewDetails
            });
        }

        private void LoadData()
        {
            try
            {
                DatabaseHelper.InitializeDatabase();
                UpdateStats();
                LoadHistoryData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inicializando: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CboLicenseLevel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboLicenseLevel == null) return;

            var level = (LicenseLevel)(cboLicenseLevel.SelectedIndex + 1);
            var defaults = LicenseHelper.GetDefaultsForLevel(level);

            if (numMaxUsers != null) numMaxUsers.Value = defaults.maxUsers;
            if (numDays != null) numDays.Value = defaults.days;

            if (chkFinanzas != null) chkFinanzas.Checked = (defaults.modules & ERPModule.Finanzas) != 0;
            if (chkInventario != null) chkInventario.Checked = (defaults.modules & ERPModule.Inventario) != 0;
            if (chkAdministracion != null) chkAdministracion.Checked = (defaults.modules & ERPModule.Administracion) != 0;
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validations
                if (string.IsNullOrWhiteSpace(txtMachineId?.Text))
                {
                    MessageBox.Show("Ingrese el Machine ID del cliente", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMachineId?.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCompanyName?.Text))
                {
                    MessageBox.Show("Ingrese el nombre de la empresa", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCompanyName?.Focus();
                    return;
                }

                // Build modules
                ERPModule modules = ERPModule.None;
                if (chkFinanzas?.Checked == true) modules |= ERPModule.Finanzas;
                if (chkInventario?.Checked == true) modules |= ERPModule.Inventario;
                if (chkAdministracion?.Checked == true) modules |= ERPModule.Administracion;

                if (modules == ERPModule.None)
                {
                    MessageBox.Show("Seleccione al menos un módulo", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Create LicenseInfo
                var licenseInfo = new LicenseInfo
                {
                    MachineId = txtMachineId!.Text.Trim(),
                    CompanyName = txtCompanyName!.Text.Trim(),
                    ContactEmail = txtContactEmail?.Text.Trim() ?? "",
                    Level = (LicenseLevel)(cboLicenseLevel!.SelectedIndex + 1),
                    AllowedModules = modules,
                    MaxUsers = (int)numMaxUsers!.Value,
                    IssueDate = DateTime.Now,
                    ExpirationDate = dtpExpiration!.Value.Date
                };

                // Generate license
                string licenseKey = LicenseHelper.GenerateLicense(licenseInfo);

                // Save to database
                string createdBy = Environment.UserName;
                string notes = txtNotes?.Text.Trim() ?? "";
                DatabaseHelper.SaveLicense(licenseInfo, licenseKey, createdBy, notes);

                // Display
                if (txtGeneratedKey != null)
                {
                    txtGeneratedKey.Text = licenseKey;
                    btnCopyKey!.Enabled = true;
                }

                UpdateStats();
                LoadHistoryData();

                MessageBox.Show(
                    $"✓ Licencia generada exitosamente\n\n" +
                    $"Empresa: {licenseInfo.CompanyName}\n" +
                    $"Nivel: {LicenseHelper.GetLevelName(licenseInfo.Level)}\n" +
                    $"Módulos: {string.Join(", ", LicenseHelper.GetModuleNames(modules))}\n" +
                    $"Usuarios: {licenseInfo.MaxUsers}\n" +
                    $"Expira: {licenseInfo.ExpirationDate:dd/MM/yyyy}",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generando licencia:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistoryData(List<LicenseHistoryRecord>? records = null)
        {
            try
            {
                if (dgvHistory == null) return;

                records ??= DatabaseHelper.GetAllLicenses();

                dgvHistory.DataSource = null;
                dgvHistory.Columns.Clear();

                dgvHistory.DataSource = records;

                // Hide some columns
                if (dgvHistory.Columns["Id"] != null) dgvHistory.Columns["Id"]!.Visible = false;
                if (dgvHistory.Columns["LicenseKey"] != null) dgvHistory.Columns["LicenseKey"]!.Visible = false;
                if (dgvHistory.Columns["MachineId"] != null) dgvHistory.Columns["MachineId"]!.Visible = false;
                if (dgvHistory.Columns["Notes"] != null) dgvHistory.Columns["Notes"]!.Visible = false;

                // Rename headers
                if (dgvHistory.Columns["CompanyName"] != null)
                    dgvHistory.Columns["CompanyName"]!.HeaderText = "Empresa";
                if (dgvHistory.Columns["ContactEmail"] != null)
                    dgvHistory.Columns["ContactEmail"]!.HeaderText = "Email";
                if (dgvHistory.Columns["Level"] != null)
                    dgvHistory.Columns["Level"]!.HeaderText = "Nivel";
                if (dgvHistory.Columns["AllowedModules"] != null)
                    dgvHistory.Columns["AllowedModules"]!.HeaderText = "Módulos";
                if (dgvHistory.Columns["MaxUsers"] != null)
                    dgvHistory.Columns["MaxUsers"]!.HeaderText = "Usuarios";
                if (dgvHistory.Columns["IssueDate"] != null)
                {
                    dgvHistory.Columns["IssueDate"]!.HeaderText = "Fecha Emisión";
                    dgvHistory.Columns["IssueDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvHistory.Columns["ExpirationDate"] != null)
                {
                    dgvHistory.Columns["ExpirationDate"]!.HeaderText = "Expiración";
                    dgvHistory.Columns["ExpirationDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvHistory.Columns["CreatedAt"] != null)
                {
                    dgvHistory.Columns["CreatedAt"]!.HeaderText = "Creada";
                    dgvHistory.Columns["CreatedAt"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvHistory.Columns["CreatedBy"] != null)
                    dgvHistory.Columns["CreatedBy"]!.HeaderText = "Por";
                if (dgvHistory.Columns["IsExpired"] != null)
                    dgvHistory.Columns["IsExpired"]!.HeaderText = "Expirada";
                if (dgvHistory.Columns["DaysRemaining"] != null)
                    dgvHistory.Columns["DaysRemaining"]!.HeaderText = "Días Rest.";

                var stats = DatabaseHelper.GetStatistics();
                if (lblHistoryStats != null)
                {
                    lblHistoryStats.Text = $"📊 Total: {stats.total} | ✅ Activas: {stats.activas} | ❌ Expiradas: {stats.expiradas}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando historial:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch?.Text))
                {
                    LoadHistoryData();
                    return;
                }

                var results = DatabaseHelper.SearchByCompany(txtSearch.Text);
                LoadHistoryData(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error buscando:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewDetails_Click(object? sender, EventArgs e)
        {
            if (dgvHistory?.SelectedRows.Count > 0)
            {
                var record = (LicenseHistoryRecord)dgvHistory.SelectedRows[0].DataBoundItem;

                string details = $"DETALLES DE LICENCIA\n" +
                               $"{"=".PadRight(50, '=')}\n\n" +
                               $"Empresa: {record.CompanyName}\n" +
                               $"Email: {record.ContactEmail}\n" +
                               $"Machine ID: {record.MachineId}\n\n" +
                               $"Nivel: {record.Level}\n" +
                               $"Módulos: {record.AllowedModules}\n" +
                               $"Usuarios Máx: {record.MaxUsers}\n\n" +
                               $"Fecha Emisión: {record.IssueDate:dd/MM/yyyy}\n" +
                               $"Fecha Expiración: {record.ExpirationDate:dd/MM/yyyy}\n" +
                               $"Estado: {(record.IsExpired ? "❌ EXPIRADA" : $"✅ ACTIVA ({record.DaysRemaining} días)")}\n\n" +
                               $"Creada: {record.CreatedAt:dd/MM/yyyy HH:mm}\n" +
                               $"Creada por: {record.CreatedBy}\n" +
                               $"Notas: {record.Notes}\n\n" +
                               $"CLAVE DE LICENCIA:\n" +
                               $"{record.LicenseKey}";

                var detailsForm = new Form
                {
                    Text = $"Licencia - {record.CompanyName}",
                    Size = new Size(600, 500),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                var txtDetails = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    ScrollBars = ScrollBars.Vertical,
                    Font = new Font("Consolas", 9F),
                    Dock = DockStyle.Fill,
                    Text = details
                };

                var btnCopy = new Button
                {
                    Text = "Copiar Clave",
                    Dock = DockStyle.Bottom,
                    Height = 40,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };
                btnCopy.Click += (s, ev) =>
                {
                    Clipboard.SetText(record.LicenseKey);
                    MessageBox.Show("Clave copiada al portapapeles", "Copiado",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                detailsForm.Controls.Add(txtDetails);
                detailsForm.Controls.Add(btnCopy);
                detailsForm.ShowDialog();
            }
        }

        private void UpdateStats()
        {
            var stats = DatabaseHelper.GetStatistics();
            if (lblStats != null)
            {
                lblStats.Text = $"📊 Licencias en historial: {stats.total} | ✅ Activas: {stats.activas} | ❌ Expiradas: {stats.expiradas}";
            }
        }
    }
}