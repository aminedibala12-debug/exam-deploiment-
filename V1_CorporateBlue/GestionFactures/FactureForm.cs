using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionFactures
{
    public class FactureForm : Form
    {
        public Facture Facture { get; private set; }

        private TextBox txtNumero, txtMontant, txtObservation;
        private DateTimePicker dtpDate;
        private ComboBox cmbDevise, cmbDelai, cmbMoyen;
        private Button btnSave, btnCancel;
        private bool isEdit;

        // V1 Color palette - Professional Blue
        private readonly Color PrimaryBlue = Color.FromArgb(26, 82, 160);
        private readonly Color LightBlue = Color.FromArgb(227, 236, 255);
        private readonly Color White = Color.White;
        private readonly Color DarkText = Color.FromArgb(30, 30, 30);
        private readonly Color BorderColor = Color.FromArgb(180, 200, 230);
        private readonly Color AccentBlue = Color.FromArgb(0, 120, 215);

        public FactureForm(Facture existing = null)
        {
            isEdit = existing != null;
            Facture = existing != null ? new Facture
            {
                Id = existing.Id,
                Numero = existing.Numero,
                Date = existing.Date,
                Montant = existing.Montant,
                Devise = existing.Devise,
                DelaiPaiement = existing.DelaiPaiement,
                MoyenPaiement = existing.MoyenPaiement,
                Observation = existing.Observation
            } : new Facture();

            InitializeUI();
            PopulateFields();
        }

        private void InitializeUI()
        {
            this.Text = isEdit ? "✏️  Modifier la Facture" : "➕  Nouvelle Facture";
            this.Size = new Size(520, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = White;
            this.Font = new Font("Segoe UI", 9.5f);

            // Header panel
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = PrimaryBlue
            };
            Label lblTitle = new Label
            {
                Text = isEdit ? "MODIFIER LA FACTURE" : "NOUVELLE FACTURE",
                ForeColor = White,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblTitle);
            this.Controls.Add(header);

            // Form panel
            Panel formPanel = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(520, 430),
                BackColor = White,
                Padding = new Padding(30, 20, 30, 10)
            };

            int y = 20;
            int labelW = 160;
            int fieldX = 200;
            int fieldW = 280;

            // Numéro
            AddLabel(formPanel, "Numéro :", 30, y, labelW);
            txtNumero = AddTextBox(formPanel, fieldX, y, fieldW);
            y += 50;

            // Date
            AddLabel(formPanel, "Date :", 30, y, labelW);
            dtpDate = new DateTimePicker
            {
                Location = new Point(fieldX, y),
                Size = new Size(fieldW, 30),
                Format = DateTimePickerFormat.Short,
                CalendarForeColor = DarkText,
                Font = new Font("Segoe UI", 9.5f)
            };
            formPanel.Controls.Add(dtpDate);
            y += 50;

            // Montant
            AddLabel(formPanel, "Montant :", 30, y, labelW);
            txtMontant = AddTextBox(formPanel, fieldX, y, fieldW);
            y += 50;

            // Devise
            AddLabel(formPanel, "Devise :", 30, y, labelW);
            cmbDevise = AddComboBox(formPanel, fieldX, y, fieldW, new[] { "MAD", "EUR", "USD", "GBP", "CHF" });
            y += 50;

            // Délai de paiement
            AddLabel(formPanel, "Délai de paiement :", 30, y, labelW);
            cmbDelai = AddComboBox(formPanel, fieldX, y, fieldW, new[] { "Immédiat", "7 jours", "15 jours", "30 jours", "45 jours", "60 jours", "90 jours" });
            y += 50;

            // Moyen de paiement
            AddLabel(formPanel, "Moyen de paiement :", 30, y, labelW);
            cmbMoyen = AddComboBox(formPanel, fieldX, y, fieldW, new[] { "Virement", "Chèque", "Espèces", "Carte bancaire", "Prélèvement" });
            y += 50;

            // Observation
            AddLabel(formPanel, "Observation :", 30, y, labelW);
            txtObservation = new TextBox
            {
                Location = new Point(fieldX, y),
                Size = new Size(fieldW, 60),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                BackColor = LightBlue
            };
            formPanel.Controls.Add(txtObservation);
            y += 75;

            // Buttons
            btnSave = new Button
            {
                Text = isEdit ? "💾  Enregistrer" : "✅  Créer la Facture",
                Location = new Point(fieldX, y),
                Size = new Size(130, 36),
                BackColor = PrimaryBlue,
                ForeColor = White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "✖  Annuler",
                Location = new Point(fieldX + 145, y),
                Size = new Size(110, 36),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            formPanel.Controls.Add(btnSave);
            formPanel.Controls.Add(btnCancel);
            this.Controls.Add(formPanel);
        }

        private Label AddLabel(Panel p, string text, int x, int y, int w)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(x, y + 5),
                Size = new Size(w, 25),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 70, 110)
            };
            p.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(Panel p, int x, int y, int w)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 30),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(227, 236, 255)
            };
            p.Controls.Add(tb);
            return tb;
        }

        private ComboBox AddComboBox(Panel p, int x, int y, int w, string[] items)
        {
            var cb = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f),
                BackColor = Color.FromArgb(227, 236, 255)
            };
            cb.Items.AddRange(items);
            cb.SelectedIndex = 0;
            p.Controls.Add(cb);
            return cb;
        }

        private void PopulateFields()
        {
            txtNumero.Text = Facture.Numero ?? "";
            dtpDate.Value = Facture.Date == DateTime.MinValue ? DateTime.Today : Facture.Date;
            txtMontant.Text = Facture.Montant > 0 ? Facture.Montant.ToString("F2") : "";
            cmbDevise.Text = string.IsNullOrEmpty(Facture.Devise) ? "MAD" : Facture.Devise;
            cmbDelai.Text = string.IsNullOrEmpty(Facture.DelaiPaiement) ? "30 jours" : Facture.DelaiPaiement;
            cmbMoyen.Text = string.IsNullOrEmpty(Facture.MoyenPaiement) ? "Virement" : Facture.MoyenPaiement;
            txtObservation.Text = Facture.Observation ?? "";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("Le numéro de facture est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumero.Focus();
                return;
            }

            if (!decimal.TryParse(txtMontant.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal montant) || montant < 0)
            {
                MessageBox.Show("Veuillez entrer un montant valide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontant.Focus();
                return;
            }

            Facture.Numero = txtNumero.Text.Trim();
            Facture.Date = dtpDate.Value;
            Facture.Montant = montant;
            Facture.Devise = cmbDevise.Text;
            Facture.DelaiPaiement = cmbDelai.Text;
            Facture.MoyenPaiement = cmbMoyen.Text;
            Facture.Observation = txtObservation.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
