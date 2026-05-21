namespace Lab11
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtId = new TextBox();
            txtName = new TextBox();
            cmbType = new ComboBox();
            dtpCollectionDate = new DateTimePicker();
            btnAppend = new Button();
            btnSave = new Button();
            txtSearch = new TextBox();
            cmbFilterType = new ComboBox();
            listBoxSamples = new ListBox();
            picQrCode = new PictureBox();
            btnExportPng = new Button();
            btnPrint = new Button();
            txtDescription = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picQrCode).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(41, 36);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "ID np. DNA-2026-001";
            txtId.Size = new Size(150, 27);
            txtId.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Location = new Point(41, 108);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "Nazwa próbki";
            txtName.Size = new Size(150, 27);
            txtName.TabIndex = 2;
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "DNA", "RNA", "Białko", "Inny" });
            cmbType.Location = new Point(40, 186);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(151, 28);
            cmbType.TabIndex = 3;
            // 
            // dtpCollectionDate
            // 
            dtpCollectionDate.Format = DateTimePickerFormat.Short;
            dtpCollectionDate.Location = new Point(41, 264);
            dtpCollectionDate.Name = "dtpCollectionDate";
            dtpCollectionDate.Size = new Size(150, 27);
            dtpCollectionDate.TabIndex = 4;
            // 
            // btnAppend
            // 
            btnAppend.Location = new Point(160, 421);
            btnAppend.Name = "btnAppend";
            btnAppend.Size = new Size(112, 29);
            btnAppend.TabIndex = 6;
            btnAppend.Text = "Dodaj próbkę";
            btnAppend.UseVisualStyleBackColor = true;
            btnAppend.Click += btnAppend_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(303, 421);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 29);
            btnSave.TabIndex = 7;
            btnSave.Text = "Zapisz zmiany";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(289, 36);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Szukaj po nazwie lub ID...";
            txtSearch.Size = new Size(208, 27);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbFilterType
            // 
            cmbFilterType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterType.FormattingEnabled = true;
            cmbFilterType.Items.AddRange(new object[] { "Wszystkie", "", "DNA", "", "RNA", "", "Białko", "", "Inny" });
            cmbFilterType.Location = new Point(289, 108);
            cmbFilterType.Name = "cmbFilterType";
            cmbFilterType.Size = new Size(208, 28);
            cmbFilterType.TabIndex = 9;
            cmbFilterType.SelectedIndexChanged += cmbFilterType_SelectedIndexChanged;
            // 
            // listBoxSamples
            // 
            listBoxSamples.FormattingEnabled = true;
            listBoxSamples.Location = new Point(289, 177);
            listBoxSamples.Name = "listBoxSamples";
            listBoxSamples.Size = new Size(208, 124);
            listBoxSamples.TabIndex = 10;
            listBoxSamples.SelectedIndexChanged += listBoxSamples_SelectedIndexChanged;
            // 
            // picQrCode
            // 
            picQrCode.BorderStyle = BorderStyle.FixedSingle;
            picQrCode.Location = new Point(600, 61);
            picQrCode.Name = "picQrCode";
            picQrCode.Size = new Size(136, 126);
            picQrCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQrCode.TabIndex = 11;
            picQrCode.TabStop = false;
            // 
            // btnExportPng
            // 
            btnExportPng.Location = new Point(438, 421);
            btnExportPng.Name = "btnExportPng";
            btnExportPng.Size = new Size(137, 29);
            btnExportPng.TabIndex = 12;
            btnExportPng.Text = "Eksportuj do PNG";
            btnExportPng.UseVisualStyleBackColor = true;
            btnExportPng.Click += btnExportPng_Click;
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(591, 421);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(122, 29);
            btnPrint.TabIndex = 13;
            btnPrint.Text = "Drukuj etykietę";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(41, 333);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(150, 58);
            txtDescription.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(806, 495);
            Controls.Add(txtDescription);
            Controls.Add(btnPrint);
            Controls.Add(btnExportPng);
            Controls.Add(picQrCode);
            Controls.Add(listBoxSamples);
            Controls.Add(cmbFilterType);
            Controls.Add(txtSearch);
            Controls.Add(btnSave);
            Controls.Add(btnAppend);
            Controls.Add(dtpCollectionDate);
            Controls.Add(cmbType);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picQrCode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtName;
        private ComboBox cmbType;
        private DateTimePicker dtpCollectionDate;
        private Button btnAppend;
        private Button btnSave;
        private TextBox txtSearch;
        private ComboBox cmbFilterType;
        private ListBox listBoxSamples;
        private PictureBox picQrCode;
        private Button btnExportPng;
        private Button btnPrint;
        private TextBox txtDescription;
    }
}
