namespace Lab11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseHelper.InitializeDatabase();
            cmbType.SelectedIndex = 0;
            cmbFilterType.SelectedIndex = 0;
            OdswiezListu();
        }

        private void OdswiezListu()
        {
            var samples = DatabaseHelper.GetSamples(txtSearch.Text, cmbFilterType.SelectedItem?.ToString() ?? "Wszystkie");
            listBoxSamples.DataSource = null;
            listBoxSamples.DataSource = samples;
            listBoxSamples.DisplayMember = "DisplayText";
        }

        private void btnAppend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Proszę podać unikalne ID oraz nazwę próbki!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Probka nowaProbka = new Probka
            {
                Id = txtId.Text.Trim(),
                Name = txtName.Text.Trim(),
                Type = cmbType.SelectedItem?.ToString() ?? "Inny",
                CollectionDate = dtpCollectionDate.Value,
                Description = txtDescription.Text.Trim()
            };

            try
            {
                DatabaseHelper.AddSample(nowaProbka);

                txtId.Clear();
                txtName.Clear();
                txtDescription.Clear();
                dtpCollectionDate.Value = DateTime.Now;
                cmbType.SelectedIndex = 0;

                OdswiezListu();

                MessageBox.Show("Próbka została pomyślnie dodana do bazy!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas dodawania próbki: {ex.Message}\nUpewnij się, że ID jest unikalne.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
