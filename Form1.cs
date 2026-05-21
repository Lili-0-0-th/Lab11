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

        private void listBoxSamples_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSamples.SelectedItem is Probka wybranaProbka)
            {
                txtId.Text = wybranaProbka.Id;
                txtName.Text = wybranaProbka.Name;
                cmbType.SelectedItem = wybranaProbka.Type;
                dtpCollectionDate.Value = wybranaProbka.CollectionDate;
                txtDescription.Text = wybranaProbka.Description;

                string qrData = $"ID: {wybranaProbka.Id}\n" +
                                $"Nazwa: {wybranaProbka.Name}\n" +
                                $"Typ: {wybranaProbka.Type}\n" +
                                $"Data: {wybranaProbka.CollectionDate:yyyy-MM-dd}";

                using (var qrGenerator = new QRCoder.QRCodeGenerator())
                {
                    using (var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCoder.QRCodeGenerator.ECCLevel.M))
                    {
                        using (var qrCode = new QRCoder.BitmapByteQRCode(qrCodeData))
                        {
                            byte[] qrBytes = qrCode.GetGraphic(20);
                            using (var ms = new System.IO.MemoryStream(qrBytes))
                            {
                                picQrCode.Image?.Dispose();
                                picQrCode.Image = Image.FromStream(ms);
                            }
                        }
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            OdswiezListu();
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            OdswiezListu();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (listBoxSamples.SelectedItem is Probka wybranaProbka)
            {
                wybranaProbka.Name = txtName.Text.Trim();
                wybranaProbka.Type = cmbType.SelectedItem?.ToString() ?? "Inny";
                wybranaProbka.CollectionDate = dtpCollectionDate.Value;
                wybranaProbka.Description = txtDescription.Text.Trim();

                try
                {
                    DatabaseHelper.UpdateSample(wybranaProbka);
                    OdswiezListu();

                    MessageBox.Show("Zmiany zostały pomyślnie zapisane!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Błąd podczas aktualizacji: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Najpierw wybierz próbkę z listy!", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExportPng_Click(object sender, EventArgs e)
        {
            if (picQrCode.Image == null)
            {
                MessageBox.Show("Najpierw wybierz próbkę, aby wygenerować kod QR!", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listBoxSamples.SelectedItem is Probka wybranaProbka)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Plik PNG (*.png)|*.png";
                sfd.FileName = $"QR_{wybranaProbka.Id}.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Bitmap cloneBitmap = new Bitmap(picQrCode.Image))
                        {
                            cloneBitmap.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        }
                        MessageBox.Show("Kod QR został pomyślnie zapisany!", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Błąd podczas zapisu pliku: {ex.Message}\nSpróbuj zapisać w innym miejscu (np. Pulpit).", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (picQrCode.Image == null || !(listBoxSamples.SelectedItem is Probka))
            {
                MessageBox.Show("Najpierw wybierz próbkę do wydruku!", "Uwaga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
            pd.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(PrintDocument_PrintPage);

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = pd;
            printDialog.AllowSelection = false;
            printDialog.AllowSomePages = false;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                PrintPreviewDialog previewDialog = new PrintPreviewDialog();
                previewDialog.Document = pd;
                previewDialog.WindowState = FormWindowState.Maximized;

                previewDialog.ShowDialog();
            }
        }

        private void PrintDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            if (listBoxSamples.SelectedItem is Probka wybranaProbka && picQrCode.Image != null)
            {
                Font titleFont = new Font("Arial", 14, FontStyle.Bold);
                Font textFont = new Font("Arial", 10, FontStyle.Regular);

                int x = 50;
                int y = 50;

                Pen blackPen = new Pen(Color.Black, 2);
                e.Graphics.DrawRectangle(blackPen, x, y, 400, 150); 
                e.Graphics.DrawImage(picQrCode.Image, x + 10, y + 10, 130, 130);

                int textX = x + 160;
                e.Graphics.DrawString("ETYKIETA PRÓBKI", titleFont, Brushes.DarkSlateBlue, textX, y + 15);
                e.Graphics.DrawString($"ID: {wybranaProbka.Id}", textFont, Brushes.Black, textX, y + 50);
                e.Graphics.DrawString($"Nazwa: {wybranaProbka.Name}", textFont, Brushes.Black, textX, y + 75);
                e.Graphics.DrawString($"Typ: {wybranaProbka.Type}", textFont, Brushes.Black, textX, y + 100);
                e.Graphics.DrawString($"Data: {wybranaProbka.CollectionDate:yyyy-MM-dd}", textFont, Brushes.Gray, textX, y + 120);
            }
        }
    }
}
