namespace LibraryApp
{
    partial class LibraryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LibraryForm));
            cover = new GroupBox();
            btnSubmit = new Button();
            txtUpdatedAt = new TextBox();
            txtCreatedAt = new TextBox();
            lblUpdatedAt = new Label();
            lblCreatedAt = new Label();
            label2 = new Label();
            line3 = new Label();
            lblAudit = new Label();
            txtAvailableCopies = new TextBox();
            txtTotalCopies = new TextBox();
            line1 = new Label();
            lblAvailableCopies = new Label();
            lblTotalCopies = new Label();
            btnAddCopy = new Button();
            line = new Label();
            lblCopies = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            publisherGroupBox = new GroupBox();
            lblContactEmail = new Label();
            lblAddress = new Label();
            txtEmail = new TextBox();
            txtWebsite = new TextBox();
            lblWebsite = new Label();
            txtPublisherAddress = new TextBox();
            txtPublisherName = new TextBox();
            lblPublisherName = new Label();
            grpAuthor = new GroupBox();
            txtNationality = new TextBox();
            lblNationality = new Label();
            DobDateTimePicker = new DateTimePicker();
            lblDob = new Label();
            txtBiography = new TextBox();
            lblBiography = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            grpBookDetails = new GroupBox();
            txtNoOfPages = new TextBox();
            lblNoOfPages = new Label();
            txtLanuage = new TextBox();
            lblLanguage = new Label();
            GenreCombobox = new ComboBox();
            lblGenre = new Label();
            txtEdition = new TextBox();
            lblEdition = new Label();
            txtPublishedYear = new TextBox();
            lblPublishedYear = new Label();
            txtBookTitle = new TextBox();
            lblBookTitle = new Label();
            txtISBN = new TextBox();
            lblISBN = new Label();
            cover.SuspendLayout();
            publisherGroupBox.SuspendLayout();
            grpAuthor.SuspendLayout();
            grpBookDetails.SuspendLayout();
            SuspendLayout();
            // 
            // cover
            // 
            cover.BackColor = Color.White;
            cover.Controls.Add(btnSubmit);
            cover.Controls.Add(txtUpdatedAt);
            cover.Controls.Add(txtCreatedAt);
            cover.Controls.Add(lblUpdatedAt);
            cover.Controls.Add(lblCreatedAt);
            cover.Controls.Add(label2);
            cover.Controls.Add(line3);
            cover.Controls.Add(lblAudit);
            cover.Controls.Add(txtAvailableCopies);
            cover.Controls.Add(txtTotalCopies);
            cover.Controls.Add(line1);
            cover.Controls.Add(lblAvailableCopies);
            cover.Controls.Add(lblTotalCopies);
            cover.Controls.Add(btnAddCopy);
            cover.Controls.Add(line);
            cover.Controls.Add(lblCopies);
            cover.Controls.Add(lblSubtitle);
            cover.Controls.Add(lblTitle);
            cover.Controls.Add(publisherGroupBox);
            cover.Controls.Add(grpAuthor);
            cover.Controls.Add(grpBookDetails);
            cover.Location = new Point(28, 21);
            cover.Name = "cover";
            cover.Size = new Size(1386, 1031);
            cover.TabIndex = 0;
            cover.TabStop = false;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(166, 124, 82);
            btnSubmit.Cursor = Cursors.Hand;
            btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(633, 977);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(143, 46);
            btnSubmit.TabIndex = 49;
            btnSubmit.Text = "Submit Book";
            btnSubmit.UseVisualStyleBackColor = false;
            // 
            // txtUpdatedAt
            // 
            txtUpdatedAt.BackColor = SystemColors.Control;
            txtUpdatedAt.BorderStyle = BorderStyle.FixedSingle;
            txtUpdatedAt.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUpdatedAt.Location = new Point(933, 954);
            txtUpdatedAt.MaxLength = 255;
            txtUpdatedAt.Name = "txtUpdatedAt";
            txtUpdatedAt.ReadOnly = true;
            txtUpdatedAt.Size = new Size(320, 34);
            txtUpdatedAt.TabIndex = 48;
            // 
            // txtCreatedAt
            // 
            txtCreatedAt.BackColor = SystemColors.Control;
            txtCreatedAt.BorderStyle = BorderStyle.FixedSingle;
            txtCreatedAt.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCreatedAt.Location = new Point(45, 954);
            txtCreatedAt.MaxLength = 255;
            txtCreatedAt.Name = "txtCreatedAt";
            txtCreatedAt.ReadOnly = true;
            txtCreatedAt.Size = new Size(320, 34);
            txtCreatedAt.TabIndex = 35;
            // 
            // lblUpdatedAt
            // 
            lblUpdatedAt.AutoSize = true;
            lblUpdatedAt.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUpdatedAt.Location = new Point(933, 923);
            lblUpdatedAt.Name = "lblUpdatedAt";
            lblUpdatedAt.Size = new Size(108, 28);
            lblUpdatedAt.TabIndex = 47;
            lblUpdatedAt.Text = "Updated At";
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.AutoSize = true;
            lblCreatedAt.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreatedAt.Location = new Point(45, 923);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.Size = new Size(102, 28);
            lblCreatedAt.TabIndex = 36;
            lblCreatedAt.Text = "Created At";
            // 
            // label2
            // 
            label2.BackColor = Color.Black;
            label2.Location = new Point(697, 903);
            label2.Name = "label2";
            label2.Size = new Size(665, 2);
            label2.TabIndex = 46;
            label2.Text = "label2";
            // 
            // line3
            // 
            line3.BackColor = Color.Black;
            line3.Location = new Point(25, 903);
            line3.Name = "line3";
            line3.Size = new Size(663, 2);
            line3.TabIndex = 45;
            line3.Text = "label2";
            // 
            // lblAudit
            // 
            lblAudit.AutoSize = true;
            lblAudit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAudit.Location = new Point(45, 871);
            lblAudit.Name = "lblAudit";
            lblAudit.Size = new Size(77, 32);
            lblAudit.TabIndex = 44;
            lblAudit.Text = "Audit";
            // 
            // txtAvailableCopies
            // 
            txtAvailableCopies.BorderStyle = BorderStyle.None;
            txtAvailableCopies.Font = new Font("Segoe UI", 10F);
            txtAvailableCopies.Location = new Point(324, 825);
            txtAvailableCopies.Name = "txtAvailableCopies";
            txtAvailableCopies.Size = new Size(21, 27);
            txtAvailableCopies.TabIndex = 43;
            txtAvailableCopies.Text = "0";
            txtAvailableCopies.TextAlign = HorizontalAlignment.Center;
            txtAvailableCopies.TextChanged += txtAvailableCopies_TextChanged;
            // 
            // txtTotalCopies
            // 
            txtTotalCopies.BorderStyle = BorderStyle.None;
            txtTotalCopies.Font = new Font("Segoe UI", 10F);
            txtTotalCopies.Location = new Point(148, 827);
            txtTotalCopies.Name = "txtTotalCopies";
            txtTotalCopies.Size = new Size(21, 27);
            txtTotalCopies.TabIndex = 42;
            txtTotalCopies.Text = "0";
            txtTotalCopies.TextAlign = HorizontalAlignment.Center;
            txtTotalCopies.TextChanged += txtTotalCopies_TextChanged;
            // 
            // line1
            // 
            line1.BackColor = Color.Black;
            line1.ForeColor = SystemColors.ControlLightLight;
            line1.Location = new Point(175, 827);
            line1.Name = "line1";
            line1.Size = new Size(2, 25);
            line1.TabIndex = 41;
            // 
            // lblAvailableCopies
            // 
            lblAvailableCopies.AutoSize = true;
            lblAvailableCopies.ForeColor = Color.Olive;
            lblAvailableCopies.Location = new Point(183, 827);
            lblAvailableCopies.Name = "lblAvailableCopies";
            lblAvailableCopies.Size = new Size(146, 25);
            lblAvailableCopies.TabIndex = 40;
            lblAvailableCopies.Text = "AvailableCopies :";
            // 
            // lblTotalCopies
            // 
            lblTotalCopies.AutoSize = true;
            lblTotalCopies.ForeColor = Color.Olive;
            lblTotalCopies.Location = new Point(45, 827);
            lblTotalCopies.Name = "lblTotalCopies";
            lblTotalCopies.Size = new Size(112, 25);
            lblTotalCopies.TabIndex = 39;
            lblTotalCopies.Text = "TotalCopies :";
            // 
            // btnAddCopy
            // 
            btnAddCopy.BackColor = Color.WhiteSmoke;
            btnAddCopy.ForeColor = Color.FromArgb(128, 64, 64);
            btnAddCopy.Location = new Point(45, 756);
            btnAddCopy.Name = "btnAddCopy";
            btnAddCopy.Size = new Size(169, 52);
            btnAddCopy.TabIndex = 38;
            btnAddCopy.Text = "Add Copy";
            btnAddCopy.UseVisualStyleBackColor = false;
            // 
            // line
            // 
            line.BackColor = Color.Black;
            line.Location = new Point(28, 724);
            line.Name = "line";
            line.Size = new Size(1334, 2);
            line.TabIndex = 37;
            line.Text = "label2";
            // 
            // lblCopies
            // 
            lblCopies.AutoSize = true;
            lblCopies.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCopies.Location = new Point(45, 692);
            lblCopies.Name = "lblCopies";
            lblCopies.Size = new Size(90, 32);
            lblCopies.TabIndex = 34;
            lblCopies.Text = "Copies";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.White;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = SystemColors.ControlDarkDark;
            lblSubtitle.Location = new Point(420, 41);
            lblSubtitle.Margin = new Padding(6, 5, 6, 5);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Padding = new Padding(6, 5, 6, 5);
            lblSubtitle.Size = new Size(475, 38);
            lblSubtitle.TabIndex = 30;
            lblSubtitle.Text = "Enter the details for the new book aggregate below.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Brown;
            lblTitle.Location = new Point(409, -6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(501, 54);
            lblTitle.TabIndex = 29;
            lblTitle.Text = "Add New Book to Library";
            // 
            // publisherGroupBox
            // 
            publisherGroupBox.BackColor = Color.White;
            publisherGroupBox.Controls.Add(lblContactEmail);
            publisherGroupBox.Controls.Add(lblAddress);
            publisherGroupBox.Controls.Add(txtEmail);
            publisherGroupBox.Controls.Add(txtWebsite);
            publisherGroupBox.Controls.Add(lblWebsite);
            publisherGroupBox.Controls.Add(txtPublisherAddress);
            publisherGroupBox.Controls.Add(txtPublisherName);
            publisherGroupBox.Controls.Add(lblPublisherName);
            publisherGroupBox.FlatStyle = FlatStyle.Flat;
            publisherGroupBox.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            publisherGroupBox.Location = new Point(913, 99);
            publisherGroupBox.Name = "publisherGroupBox";
            publisherGroupBox.Size = new Size(449, 573);
            publisherGroupBox.TabIndex = 33;
            publisherGroupBox.TabStop = false;
            publisherGroupBox.Text = "Publisher";
            // 
            // lblContactEmail
            // 
            lblContactEmail.AutoSize = true;
            lblContactEmail.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactEmail.Location = new Point(20, 263);
            lblContactEmail.Name = "lblContactEmail";
            lblContactEmail.Size = new Size(126, 28);
            lblContactEmail.TabIndex = 23;
            lblContactEmail.Text = "Contact Email";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(20, 186);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(80, 28);
            lblAddress.TabIndex = 22;
            lblAddress.Text = "Address";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.Ivory;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(20, 291);
            txtEmail.MaxLength = 255;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(320, 34);
            txtEmail.TabIndex = 21;
            // 
            // txtWebsite
            // 
            txtWebsite.BackColor = Color.Ivory;
            txtWebsite.BorderStyle = BorderStyle.FixedSingle;
            txtWebsite.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtWebsite.Location = new Point(20, 145);
            txtWebsite.MaxLength = 255;
            txtWebsite.Name = "txtWebsite";
            txtWebsite.Size = new Size(320, 34);
            txtWebsite.TabIndex = 20;
            // 
            // lblWebsite
            // 
            lblWebsite.AutoSize = true;
            lblWebsite.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWebsite.Location = new Point(20, 114);
            lblWebsite.Name = "lblWebsite";
            lblWebsite.Size = new Size(78, 28);
            lblWebsite.TabIndex = 18;
            lblWebsite.Text = "Website";
            // 
            // txtPublisherAddress
            // 
            txtPublisherAddress.BackColor = Color.Ivory;
            txtPublisherAddress.BorderStyle = BorderStyle.FixedSingle;
            txtPublisherAddress.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPublisherAddress.Location = new Point(20, 217);
            txtPublisherAddress.MaxLength = 255;
            txtPublisherAddress.Name = "txtPublisherAddress";
            txtPublisherAddress.Size = new Size(320, 34);
            txtPublisherAddress.TabIndex = 17;
            // 
            // txtPublisherName
            // 
            txtPublisherName.BackColor = Color.Ivory;
            txtPublisherName.BorderStyle = BorderStyle.FixedSingle;
            txtPublisherName.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPublisherName.Location = new Point(20, 66);
            txtPublisherName.MaxLength = 255;
            txtPublisherName.Name = "txtPublisherName";
            txtPublisherName.Size = new Size(320, 34);
            txtPublisherName.TabIndex = 15;
            // 
            // lblPublisherName
            // 
            lblPublisherName.AutoSize = true;
            lblPublisherName.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPublisherName.Location = new Point(20, 35);
            lblPublisherName.Name = "lblPublisherName";
            lblPublisherName.Size = new Size(62, 28);
            lblPublisherName.TabIndex = 15;
            lblPublisherName.Text = "Name";
            // 
            // grpAuthor
            // 
            grpAuthor.BackColor = Color.White;
            grpAuthor.Controls.Add(txtNationality);
            grpAuthor.Controls.Add(lblNationality);
            grpAuthor.Controls.Add(DobDateTimePicker);
            grpAuthor.Controls.Add(lblDob);
            grpAuthor.Controls.Add(txtBiography);
            grpAuthor.Controls.Add(lblBiography);
            grpAuthor.Controls.Add(txtFullName);
            grpAuthor.Controls.Add(lblFullName);
            grpAuthor.FlatStyle = FlatStyle.Flat;
            grpAuthor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpAuthor.ForeColor = Color.Black;
            grpAuthor.Location = new Point(465, 99);
            grpAuthor.Name = "grpAuthor";
            grpAuthor.Size = new Size(449, 573);
            grpAuthor.TabIndex = 32;
            grpAuthor.TabStop = false;
            grpAuthor.Text = "Author";
            // 
            // txtNationality
            // 
            txtNationality.BackColor = Color.Ivory;
            txtNationality.BorderStyle = BorderStyle.FixedSingle;
            txtNationality.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNationality.Location = new Point(21, 372);
            txtNationality.MaxLength = 255;
            txtNationality.Name = "txtNationality";
            txtNationality.Size = new Size(320, 34);
            txtNationality.TabIndex = 8;
            // 
            // lblNationality
            // 
            lblNationality.AutoSize = true;
            lblNationality.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNationality.Location = new Point(21, 341);
            lblNationality.Name = "lblNationality";
            lblNationality.Size = new Size(101, 28);
            lblNationality.TabIndex = 7;
            lblNationality.Text = "Nationality";
            // 
            // DobDateTimePicker
            // 
            DobDateTimePicker.CalendarFont = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DobDateTimePicker.CalendarMonthBackground = Color.Ivory;
            DobDateTimePicker.CalendarTitleBackColor = Color.Ivory;
            DobDateTimePicker.CalendarTitleForeColor = Color.Black;
            DobDateTimePicker.Checked = false;
            DobDateTimePicker.CustomFormat = "dd/MM/yyyy";
            DobDateTimePicker.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DobDateTimePicker.Format = DateTimePickerFormat.Custom;
            DobDateTimePicker.Location = new Point(21, 291);
            DobDateTimePicker.Name = "DobDateTimePicker";
            DobDateTimePicker.Size = new Size(320, 34);
            DobDateTimePicker.TabIndex = 6;
            // 
            // lblDob
            // 
            lblDob.AutoSize = true;
            lblDob.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDob.Location = new Point(21, 263);
            lblDob.Name = "lblDob";
            lblDob.Size = new Size(122, 28);
            lblDob.TabIndex = 5;
            lblDob.Text = "Date Of Birth";
            // 
            // txtBiography
            // 
            txtBiography.BackColor = Color.Ivory;
            txtBiography.BorderStyle = BorderStyle.FixedSingle;
            txtBiography.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBiography.Location = new Point(21, 139);
            txtBiography.Multiline = true;
            txtBiography.Name = "txtBiography";
            txtBiography.Size = new Size(320, 112);
            txtBiography.TabIndex = 4;
            // 
            // lblBiography
            // 
            lblBiography.AutoSize = true;
            lblBiography.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBiography.Location = new Point(21, 108);
            lblBiography.Name = "lblBiography";
            lblBiography.Size = new Size(97, 28);
            lblBiography.TabIndex = 3;
            lblBiography.Text = "Biography";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.Ivory;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(21, 66);
            txtFullName.MaxLength = 255;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(320, 34);
            txtFullName.TabIndex = 2;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(21, 35);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(95, 28);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // grpBookDetails
            // 
            grpBookDetails.BackColor = Color.White;
            grpBookDetails.Controls.Add(txtNoOfPages);
            grpBookDetails.Controls.Add(lblNoOfPages);
            grpBookDetails.Controls.Add(txtLanuage);
            grpBookDetails.Controls.Add(lblLanguage);
            grpBookDetails.Controls.Add(GenreCombobox);
            grpBookDetails.Controls.Add(lblGenre);
            grpBookDetails.Controls.Add(txtEdition);
            grpBookDetails.Controls.Add(lblEdition);
            grpBookDetails.Controls.Add(txtPublishedYear);
            grpBookDetails.Controls.Add(lblPublishedYear);
            grpBookDetails.Controls.Add(txtBookTitle);
            grpBookDetails.Controls.Add(lblBookTitle);
            grpBookDetails.Controls.Add(txtISBN);
            grpBookDetails.Controls.Add(lblISBN);
            grpBookDetails.FlatStyle = FlatStyle.Flat;
            grpBookDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpBookDetails.ForeColor = Color.Black;
            grpBookDetails.Location = new Point(25, 99);
            grpBookDetails.Name = "grpBookDetails";
            grpBookDetails.Size = new Size(449, 573);
            grpBookDetails.TabIndex = 31;
            grpBookDetails.TabStop = false;
            grpBookDetails.Text = "Book Details";
            // 
            // txtNoOfPages
            // 
            txtNoOfPages.BackColor = Color.Ivory;
            txtNoOfPages.BorderStyle = BorderStyle.FixedSingle;
            txtNoOfPages.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoOfPages.Location = new Point(20, 529);
            txtNoOfPages.MaxLength = 255;
            txtNoOfPages.Name = "txtNoOfPages";
            txtNoOfPages.Size = new Size(320, 34);
            txtNoOfPages.TabIndex = 14;
            // 
            // lblNoOfPages
            // 
            lblNoOfPages.AutoSize = true;
            lblNoOfPages.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoOfPages.Location = new Point(20, 498);
            lblNoOfPages.Name = "lblNoOfPages";
            lblNoOfPages.Size = new Size(161, 28);
            lblNoOfPages.TabIndex = 13;
            lblNoOfPages.Text = "Number Of Pages";
            // 
            // txtLanuage
            // 
            txtLanuage.BackColor = Color.Ivory;
            txtLanuage.BorderStyle = BorderStyle.FixedSingle;
            txtLanuage.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLanuage.Location = new Point(20, 452);
            txtLanuage.MaxLength = 255;
            txtLanuage.Name = "txtLanuage";
            txtLanuage.Size = new Size(320, 34);
            txtLanuage.TabIndex = 12;
            // 
            // lblLanguage
            // 
            lblLanguage.AutoSize = true;
            lblLanguage.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLanguage.Location = new Point(20, 421);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(95, 28);
            lblLanguage.TabIndex = 11;
            lblLanguage.Text = "Language";
            // 
            // GenreCombobox
            // 
            GenreCombobox.BackColor = Color.Ivory;
            GenreCombobox.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            GenreCombobox.FormattingEnabled = true;
            GenreCombobox.Items.AddRange(new object[] { "Select a genre", "Fiction", "Non-Fiction", " Biography", "Science", "History", "Fantasy", "Mystery", "Romance", "Children", "Other" });
            GenreCombobox.Location = new Point(20, 372);
            GenreCombobox.Name = "GenreCombobox";
            GenreCombobox.Size = new Size(320, 36);
            GenreCombobox.TabIndex = 10;
            GenreCombobox.Text = "Select a genre...";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGenre.Location = new Point(20, 341);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(63, 28);
            lblGenre.TabIndex = 8;
            lblGenre.Text = "Genre";
            // 
            // txtEdition
            // 
            txtEdition.BackColor = Color.Ivory;
            txtEdition.BorderStyle = BorderStyle.FixedSingle;
            txtEdition.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEdition.Location = new Point(20, 294);
            txtEdition.MaxLength = 50;
            txtEdition.Name = "txtEdition";
            txtEdition.Size = new Size(320, 34);
            txtEdition.TabIndex = 7;
            // 
            // lblEdition
            // 
            lblEdition.AutoSize = true;
            lblEdition.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEdition.Location = new Point(20, 263);
            lblEdition.Name = "lblEdition";
            lblEdition.Size = new Size(69, 28);
            lblEdition.TabIndex = 6;
            lblEdition.Text = "Edition";
            // 
            // txtPublishedYear
            // 
            txtPublishedYear.BackColor = Color.Ivory;
            txtPublishedYear.BorderStyle = BorderStyle.FixedSingle;
            txtPublishedYear.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPublishedYear.Location = new Point(20, 217);
            txtPublishedYear.Name = "txtPublishedYear";
            txtPublishedYear.Size = new Size(320, 34);
            txtPublishedYear.TabIndex = 5;
            // 
            // lblPublishedYear
            // 
            lblPublishedYear.AutoSize = true;
            lblPublishedYear.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPublishedYear.Location = new Point(20, 186);
            lblPublishedYear.Name = "lblPublishedYear";
            lblPublishedYear.Size = new Size(133, 28);
            lblPublishedYear.TabIndex = 4;
            lblPublishedYear.Text = "Published Year";
            // 
            // txtBookTitle
            // 
            txtBookTitle.BackColor = Color.Ivory;
            txtBookTitle.BorderStyle = BorderStyle.FixedSingle;
            txtBookTitle.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBookTitle.Location = new Point(20, 139);
            txtBookTitle.MaxLength = 255;
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(320, 34);
            txtBookTitle.TabIndex = 3;
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBookTitle.Location = new Point(20, 108);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(46, 28);
            lblBookTitle.TabIndex = 2;
            lblBookTitle.Text = "Title";
            // 
            // txtISBN
            // 
            txtISBN.BackColor = Color.Ivory;
            txtISBN.BorderStyle = BorderStyle.FixedSingle;
            txtISBN.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtISBN.Location = new Point(20, 66);
            txtISBN.MaxLength = 17;
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(320, 34);
            txtISBN.TabIndex = 1;
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Font = new Font("Segoe UI Light", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblISBN.Location = new Point(20, 35);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(52, 28);
            lblISBN.TabIndex = 0;
            lblISBN.Text = "ISBN";
            // 
            // LibraryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(1468, 944);
            Controls.Add(cover);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Off;
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "LibraryForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LibraryApp";
            Load += LibraryForm_Load;
            cover.ResumeLayout(false);
            cover.PerformLayout();
            publisherGroupBox.ResumeLayout(false);
            publisherGroupBox.PerformLayout();
            grpAuthor.ResumeLayout(false);
            grpAuthor.PerformLayout();
            grpBookDetails.ResumeLayout(false);
            grpBookDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox cover;
        private Button btnSubmit;
        private TextBox txtUpdatedAt;
        private TextBox txtCreatedAt;
        private Label lblUpdatedAt;
        private Label lblCreatedAt;
        private Label label2;
        private Label line3;
        private Label lblAudit;
        private TextBox txtAvailableCopies;
        private TextBox txtTotalCopies;
        private Label line1;
        private Label lblAvailableCopies;
        private Label lblTotalCopies;
        private Button btnAddCopy;
        private Label line;
        private Label lblCopies;
        private Label lblSubtitle;
        private Label lblTitle;
        private GroupBox publisherGroupBox;
        private Label lblContactEmail;
        private Label lblAddress;
        private TextBox txtEmail;
        private TextBox txtWebsite;
        private Label lblWebsite;
        private TextBox txtPublisherAddress;
        private TextBox txtPublisherName;
        private Label lblPublisherName;
        private GroupBox grpAuthor;
        private TextBox txtNationality;
        private Label lblNationality;
        private DateTimePicker DobDateTimePicker;
        private Label lblDob;
        private TextBox txtBiography;
        private Label lblBiography;
        private TextBox txtFullName;
        private Label lblFullName;
        private GroupBox grpBookDetails;
        private TextBox txtNoOfPages;
        private Label lblNoOfPages;
        private TextBox txtLanuage;
        private Label lblLanguage;
        private ComboBox GenreCombobox;
        private Label lblGenre;
        private TextBox txtEdition;
        private Label lblEdition;
        private TextBox txtPublishedYear;
        private Label lblPublishedYear;
        private TextBox txtBookTitle;
        private Label lblBookTitle;
        private TextBox txtISBN;
        private Label lblISBN;
    }
}
