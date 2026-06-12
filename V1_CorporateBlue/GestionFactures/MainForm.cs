using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionFactures
{
    public class MainForm : Form
    {
        private FactureManager manager = new FactureManager();
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private Label lblTotal, lblCount;
        private TextBox txtSearch;

        // V1 Color palette - Professional Blue Corporate
        private readonly Color PrimaryBlue = Color.FromArgb(26, 82, 160);
        private readonly Color HeaderBlue = Color.FromArgb(15, 55, 120);
        private readonly Color LightBlue = Color.FromArgb(227, 236, 255);
        private readonly Color AccentBlue = Color.FromArgb(0, 120, 215);
        private readonly Color White = Color.White;
        private readonly Color RowAlt = Color.FromArgb(240, 245, 255);
        private readonly Color DarkText = Color.FromArgb(20, 20, 40);
        private readonly Color GreenOk = Color.FromArgb(40, 167, 69);
        private readonly Color RedDanger = Color.FromArgb(220, 53, 69);

        public MainForm()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "💼  Gestion des Factures — V1 Corporate Blue";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 255);
            this.Font = new Font("Segoe UI", 9.5f);
            this.MinimumSize = new Size(900, 550);

            // ── TOP HEADER ──────────────────────────────────────────────
            Panel pHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = PrimaryBlue
            };

            Label lblAppTitle = new Label
            {
                Text = "GESTION DES FACTURES",
                ForeColor = White,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            Label lblSub = new Label
            {
                Text = "Application de suivi et gestion des factures",
                ForeColor = Color.FromArgb(180, 210, 255),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(22, 46)
            };

            pHeader.Controls.Add(lblAppTitle);
            pHeader.Controls.Add(lblSub);
            this.Controls.Add(pHeader);

            // ── TOOLBAR ─────────────────────────────────────────────────
            Panel pToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = HeaderBlue,
                Padding = new Padding(10, 10, 10, 10)
            };

            btnAdd = MakeToolbarBtn("➕  Nouvelle Facture", GreenOk, 10);
            btnEdit = MakeToolbarBtn("✏️  Modifier", AccentBlue, 180);
            btnDelete = MakeToolbarBtn("🗑️  Supprimer", RedDanger, 310);
            btnRefresh = MakeToolbarBtn("🔄  Actualiser", Color.FromArgb(108, 117, 125), 420);

            Label lblSearchLbl = new Label
            {
                Text = "🔍 Recherche :",
                ForeColor = White,
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(560, 18)
            };

            txtSearch = new TextBox
            {
                Location = new Point(660, 14),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(220, 230, 255),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => FilterData(txtSearch.Text);

            pToolbar.Controls.Add(btnAdd);
            pToolbar.Controls.Add(btnEdit);
            pToolbar.Controls.Add(btnDelete);
            pToolbar.Controls.Add(btnRefresh);
            pToolbar.Controls.Add(lblSearchLbl);
            pToolbar.Controls.Add(txtSearch);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadData();

            this.Controls.Add(pToolbar);

            // ── DATAGRIDVIEW ─────────────────────────────────────────────
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5f),
                GridColor = Color.FromArgb(210, 220, 240),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                RowTemplate = { Height = 36 }
            };

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = PrimaryBlue,
                ForeColor = White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(5)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                ForeColor = DarkText,
                SelectionBackColor = AccentBlue,
                SelectionForeColor = White,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 5, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = RowAlt,
                SelectionBackColor = AccentBlue,
                SelectionForeColor = White
            };

            dgv.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnEdit_Click(s, e); };

            // Columns
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "#", FillWeight = 4 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNumero", HeaderText = "Numéro", FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", FillWeight = 12 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMontant", HeaderText = "Montant", FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDevise", HeaderText = "Devise", FillWeight = 8 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDelai", HeaderText = "Délai Paiement", FillWeight = 14 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colMoyen", HeaderText = "Moyen Paiement", FillWeight = 16 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "colObs", HeaderText = "Observation", FillWeight = 18 });

            // ── STATUS BAR ───────────────────────────────────────────────
            Panel pStatus = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 36,
                BackColor = PrimaryBlue
            };

            lblCount = new Label
            {
                Text = "0 facture(s)",
                ForeColor = White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 9)
            };

            lblTotal = new Label
            {
                Text = "Total : 0,00 MAD",
                ForeColor = Color.FromArgb(180, 220, 255),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(200, 9)
            };

            Label lblCopyright = new Label
            {
                Text = "GestionFactures V1 © 2025 — MIAGE Casa",
                ForeColor = Color.FromArgb(160, 200, 255),
                Font = new Font("Segoe UI", 8f),
                AutoSize = true,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            lblCopyright.Location = new Point(pStatus.Width - 280, 10);

            pStatus.Controls.Add(lblCount);
            pStatus.Controls.Add(lblTotal);
            pStatus.Controls.Add(lblCopyright);
            pStatus.Resize += (s, e) => lblCopyright.Location = new Point(pStatus.Width - 280, 10);

            this.Controls.Add(dgv);
            this.Controls.Add(pStatus);
        }

        private Button MakeToolbarBtn(string text, Color bg, int x)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, 12),
                Size = new Size(120, 36),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bg, 0.2f);
            return btn;
        }

        private void LoadData()
        {
            dgv.Rows.Clear();
            decimal total = 0;
            foreach (var f in manager.GetAll())
            {
                dgv.Rows.Add(f.Id, f.Numero, f.Date.ToString("dd/MM/yyyy"), f.Montant.ToString("N2"), f.Devise, f.DelaiPaiement, f.MoyenPaiement, f.Observation);
                total += f.Montant;
            }
            UpdateStatus();
        }

        private void FilterData(string search)
        {
            dgv.Rows.Clear();
            string s = search.ToLower();
            foreach (var f in manager.GetAll())
            {
                if (string.IsNullOrEmpty(s) ||
                    f.Numero.ToLower().Contains(s) ||
                    f.MoyenPaiement.ToLower().Contains(s) ||
                    f.Observation.ToLower().Contains(s) ||
                    f.Devise.ToLower().Contains(s))
                {
                    dgv.Rows.Add(f.Id, f.Numero, f.Date.ToString("dd/MM/yyyy"), f.Montant.ToString("N2"), f.Devise, f.DelaiPaiement, f.MoyenPaiement, f.Observation);
                }
            }
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int count = dgv.Rows.Count;
            lblCount.Text = $"{count} facture(s)";
            decimal total = 0;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (decimal.TryParse(row.Cells["colMontant"].Value?.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out decimal m))
                    total += m;
            }
            lblTotal.Text = $"Total visible : {total:N2}";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FactureForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    manager.Add(form.Facture);
                    LoadData();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Sélectionnez une facture à modifier.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
            var f = manager.GetById(id);
            using (var form = new FactureForm(f))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    manager.Update(form.Facture);
                    LoadData();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0) { MessageBox.Show("Sélectionnez une facture à supprimer.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            string num = dgv.SelectedRows[0].Cells["colNumero"].Value?.ToString();
            if (MessageBox.Show($"Voulez-vous vraiment supprimer la facture « {num} » ?", "Confirmer la suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
                manager.Delete(id);
                LoadData();
            }
        }
    }
}
