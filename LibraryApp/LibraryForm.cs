using LibraryApp.Services;
using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;

namespace LibraryApp;

public partial class LibraryForm : Form
{
    private DateTime createdAt;
    private DateTime updatedAt;
    private bool isClearingForm = false;
    public Guid BookId;
    public LibraryForm()
    {
        InitializeComponent();
        isClearingForm = true;
        SetPlaceholders();
        InitializeFormEvents();
        InitializeTimestamps();
        isClearingForm = false;
    }

    private void InitializeFormEvents()
    {
        txtISBN.TextChanged += TxtISBN_TextChanged;
        txtBookTitle.TextChanged += TxtBookTitle_TextChanged;
        txtPublishedYear.TextChanged += TxtPublishedYear_TextChanged;
        txtPublishedYear.KeyPress += NumericOnly_KeyPress;
        txtEdition.TextChanged += TxtEdition_TextChanged;
        GenreCombobox.SelectedIndexChanged += GenreCombobox_SelectedIndexChanged;
        txtLanuage.TextChanged += TxtLanguage_TextChanged;
        txtNoOfPages.TextChanged += TxtNoOfPages_TextChanged;
        txtNoOfPages.KeyPress += NumericOnly_KeyPress;

        txtFullName.TextChanged += TxtFullName_TextChanged;
        txtBiography.TextChanged += TxtBiography_TextChanged;
        DobDateTimePicker.ValueChanged += DobDateTimePicker_ValueChanged;
        txtNationality.Leave += TxtNationality_TextChanged;

        txtPublisherName.TextChanged += TxtPublisherName_TextChanged;
        txtPublisherAddress.TextChanged += TxtPublisherAddress_TextChanged;
        txtWebsite.TextChanged += TxtWebsite_TextChanged;
        txtEmail.TextChanged += TxtEmail_TextChanged;

        btnAddCopy.Click += BtnAddCopy_Click;
        txtTotalCopies.KeyPress += NumericOnly_KeyPress;
        txtAvailableCopies.KeyPress += NumericOnly_KeyPress;

        btnSubmit.Click += BtnSubmit_Click;

        GenreCombobox.SelectedIndex = 0;
    }

    private void InitializeTimestamps()
    {
        createdAt = DateTime.Now;
        updatedAt = DateTime.Now;
        txtCreatedAt.Text = createdAt.ToString("dd/MM/yyyy HH:mm:ss");
        txtUpdatedAt.Text = updatedAt.ToString("dd/MM/yyyy HH:mm:ss");
    }

    private void UpdateTimestamp()
    {
        updatedAt = DateTime.Now;
        txtUpdatedAt.Text = updatedAt.ToString("dd/MM/yyyy HH:mm:ss");
    }

    private void TxtISBN_TextChanged(object? sender, EventArgs e)
    {
        if (isClearingForm)
            return;
        string isbn = txtISBN.Text.Trim().Replace("-", "");
        if (string.IsNullOrWhiteSpace(isbn))
        {
            ShowValidationError(txtISBN, "ISBN is required");
        }
        else if (!Regex.IsMatch(isbn, @"^\d{10}(\d{3})?$"))
        {
            ShowValidationError(txtISBN, "ISBN must be 10 or 13 digits");
        }
        else
        {
            ClearValidationError(txtISBN);
        }
        UpdateTimestamp();
    }

    private void TxtBookTitle_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBookTitle.Text))
        {
            ShowValidationError(txtBookTitle, "Book title is required");
        }
        else if (txtBookTitle.Text.Length < 2)
        {
            ShowValidationError(txtBookTitle, "Title must be at least 2 characters");
        }
        else
        {
            ClearValidationError(txtBookTitle);
        }
        UpdateTimestamp();
    }

    private void TxtPublishedYear_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPublishedYear.Text))
        {
            ShowValidationError(txtPublishedYear, "Published year is required");
            return;
        }

        if (!int.TryParse(txtPublishedYear.Text, out int year))
        {
            ShowValidationError(txtPublishedYear, "Invalid year format");
            return;
        }

        if (year < 1450 || year > 2100)
        {
            ShowValidationError(txtPublishedYear, $"Year must be between 1450 and {DateTime.Now.Year + 1}");
            return;
        }

        ClearValidationError(txtPublishedYear);
        UpdateTimestamp();
    }

    private void TxtEdition_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtEdition.Text))
        {
            ShowValidationError(txtEdition, "Edition is required");
            return;
        }

        ClearValidationError(txtEdition);
        UpdateTimestamp();
    }

    private void GenreCombobox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (isClearingForm) return;
        if (GenreCombobox.SelectedIndex == 0)
        {
            ShowValidationError(GenreCombobox, "Please select a genre");
            return;
        }

        ClearValidationError(GenreCombobox);
        UpdateTimestamp();
    }

    private void TxtLanguage_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLanuage.Text))
        {
            ShowValidationError(txtLanuage, "Language is required");
            return;
        }

        if (!Regex.IsMatch(txtLanuage.Text, @"^[a-z]{2}$"))
        {
            ShowValidationError(txtLanuage, "Use 2 letter language code (e.g., en, np)");
            return;
        }

        ClearValidationError(txtLanuage);
        UpdateTimestamp();
    }

    private void TxtNoOfPages_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNoOfPages.Text))
        {
            ShowValidationError(txtNoOfPages, "Number of pages is required");
            return;
        }

        if (!int.TryParse(txtNoOfPages.Text, out int pages) || pages <= 0)
        {
            ShowValidationError(txtNoOfPages, "Pages must be a positive number");
            return;
        }

        ClearValidationError(txtNoOfPages);
        UpdateTimestamp();
    }

    private void TxtFullName_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
            ShowValidationError(txtFullName, "Author name is required");
        else
            ClearValidationError(txtFullName);
        UpdateTimestamp();
    }

    private void TxtBiography_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBiography.Text))
        {
            ShowValidationError(txtBiography, "Biography is required");
            return;
        }

        if (txtBiography.Text.Length < 10)
        {
            ShowValidationError(txtBiography, "Biography must be at least 10 characters");
            return;
        }

        ClearValidationError(txtBiography);
        UpdateTimestamp();
    }

    private void DobDateTimePicker_ValueChanged(object? sender, EventArgs e)
    {
        if (DobDateTimePicker.Value > DateTime.Now.AddYears(-10))
        {
            MessageBox.Show("Author must be at least 10 years old", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DobDateTimePicker.Value = DateTime.Now.AddYears(-10);
            return;
        }

        UpdateTimestamp();
    }

    private void TxtNationality_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNationality.Text))
        {
            ShowValidationError(txtNationality, "Nationality is required");
            return;
        }

        ClearValidationError(txtNationality);
        UpdateTimestamp();
    }

    private void TxtPublisherName_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPublisherName.Text))
        {
            ClearValidationError(txtPublisherName);
            return;
        }

        ClearValidationError(txtPublisherName);
        UpdateTimestamp();
    }

    private void TxtPublisherAddress_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtPublisherAddress.Text))
        {
            ClearValidationError(txtPublisherAddress);
            return;
        }

        ClearValidationError(txtPublisherAddress);
        UpdateTimestamp();
    }

    private void TxtWebsite_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtWebsite.Text))
        {
            ClearValidationError(txtWebsite);
            return;
        }

        if (!Uri.TryCreate(txtWebsite.Text, UriKind.Absolute, out Uri? uriResult) ||
            (uriResult!.Scheme != Uri.UriSchemeHttp && uriResult!.Scheme != Uri.UriSchemeHttps))
        {
            ShowValidationError(txtWebsite!, "Invalid URL format (must start with http:// or https://)");
            return;
        }

        ClearValidationError(txtWebsite);
        UpdateTimestamp();
    }

    private void TxtEmail_TextChanged(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            ClearValidationError(txtEmail);
            return;
        }

        string emailPattern = @"^[A-Za-z0-9]+@[A-Za-z0-9]+\.[A-Za-z]{2,}$";
        if (!Regex.IsMatch(txtEmail.Text, emailPattern))
        {
            ShowValidationError(txtEmail, "Invalid email format");
            return;
        }

        ClearValidationError(txtEmail);
        UpdateTimestamp();
    }

    private void txtTotalCopies_TextChanged(object? sender, EventArgs e)
    {
        if (int.TryParse(txtTotalCopies.Text, out int total))
        {
            if (int.TryParse(txtAvailableCopies.Text, out int available))
            {
                if (available > total)
                {
                    ShowValidationError(txtAvailableCopies, "Available copies cannot exceed total copies");
                    return;
                }
            }
        }
        UpdateTimestamp();
    }

    private void txtAvailableCopies_TextChanged(object? sender, EventArgs e)
    {
        if (int.TryParse(txtAvailableCopies.Text, out int available))
        {
            if (int.TryParse(txtTotalCopies.Text, out int total))
            {
                if (available > total)
                {
                    ShowValidationError(txtAvailableCopies, "Available copies cannot exceed total copies");
                    return;
                }
            }
        }
        ClearValidationError(txtAvailableCopies);
        UpdateTimestamp();
    }

    private void BtnAddCopy_Click(object? sender, EventArgs e)
    {
        if (int.TryParse(txtTotalCopies.Text, out int total))
        {
            total++;
            txtTotalCopies.Text = total.ToString();

            if (int.TryParse(txtAvailableCopies.Text, out int available))
            {
                available++;
                txtAvailableCopies.Text = available.ToString();
            }

            UpdateTimestamp();
        }
    }

    private void BtnSubmit_Click(object? sender, EventArgs e)
    {
        if (btnSubmit.Text == "Update Book")
        {
            if (!ValidateAllFields())
            {
                MessageBox.Show("Please correct all validation errors before updating.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var bookService = new BookService();
                bookService.UpdateBook(
                    BookId,
                    txtFullName.Text.Trim(),
                    txtBiography.Text.Trim(),
                    DobDateTimePicker.Value,
                    txtNationality.Text.Trim(),
                    txtPublisherName.Text.Trim(),
                    txtPublisherAddress.Text.Trim(),
                    txtWebsite.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtISBN.Text.Trim(),
                    txtBookTitle.Text.Trim(),
                    int.Parse(txtPublishedYear.Text),
                    txtEdition.Text.Trim(),
                    GenreCombobox.SelectedItem?.ToString() ?? "N/A",
                    txtLanuage.Text.Trim(),
                    int.Parse(txtNoOfPages.Text),
                    int.Parse(txtTotalCopies.Text),
                    int.Parse(txtAvailableCopies.Text));

                MessageBox.Show("Book details updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return;
        }

        if (!ValidateAllFields())
        {
            MessageBox.Show("Please correct all validation errors before submitting.",
                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var bookService = new BookService();
            bookService.AddNewBook(
                txtFullName.Text.Trim(),
                txtBiography.Text.Trim(),
                DobDateTimePicker.Value,
                txtNationality.Text.Trim(),
                txtPublisherName.Text.Trim(),
                txtPublisherAddress.Text.Trim(),
                txtWebsite.Text.Trim(),
                txtEmail.Text.Trim(),
                txtISBN.Text.Trim(),
                txtBookTitle.Text.Trim(),
                int.Parse(txtPublishedYear.Text),
                txtEdition.Text.Trim(),
                GenreCombobox.SelectedItem?.ToString() ?? "N/A",
                txtLanuage.Text.Trim(),
                int.Parse(txtNoOfPages.Text),
                int.Parse(txtTotalCopies.Text),
                int.Parse(txtAvailableCopies.Text)
            );

            MessageBox.Show("Book added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (MessageBox.Show("Add another?", "Continue",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ClearForm();
            else
                this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool ValidateAllFields()
    {
        bool isValid = true;

        if (string.IsNullOrWhiteSpace(txtISBN.Text)) isValid = false;
        if (string.IsNullOrWhiteSpace(txtBookTitle.Text)) isValid = false;
        if (string.IsNullOrWhiteSpace(txtPublishedYear.Text)) isValid = false;
        if (string.IsNullOrWhiteSpace(txtEdition.Text)) isValid = false;
        if (GenreCombobox.SelectedIndex == 0) isValid = false;
        if (string.IsNullOrWhiteSpace(txtLanuage.Text)) isValid = false;
        if (string.IsNullOrWhiteSpace(txtNoOfPages.Text)) isValid = false;

        if (string.IsNullOrWhiteSpace(txtFullName.Text)) isValid = false;
        if (string.IsNullOrWhiteSpace(txtBiography.Text)) isValid = false;
        if (string.IsNullOrWhiteSpace(txtNationality.Text)) isValid = false;

        return isValid;
    }

    private void ClearForm()
    {
        isClearingForm = true;

        txtISBN.Clear();
        txtBookTitle.Clear();
        txtPublishedYear.Clear();
        txtEdition.Clear();
        txtLanuage.Clear();
        txtNoOfPages.Clear();
        txtFullName.Clear();
        txtBiography.Clear();
        txtNationality.Clear();
        txtPublisherName.Clear();
        txtPublisherAddress.Clear();
        txtWebsite.Clear();
        txtEmail.Clear();
        txtTotalCopies.Clear();
        txtAvailableCopies.Clear();

        GenreCombobox.SelectedIndex = 0;

        DobDateTimePicker.Value = DateTime.Now.AddYears(-10);

        InitializeTimestamps();
        ResetFieldColors();

        txtISBN.Focus();

        isClearingForm = false;
    }

    private void NumericOnly_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void ShowValidationError(Control control, string message)
    {
        control.BackColor = Color.LightPink;
        ToolTip toolTip = new ToolTip();
        toolTip.Show(message, control, 0, control.Height, 3000);
    }

    private void ClearValidationError(Control control)
    {
        if (control is TextBox)
        {
            control.BackColor = Color.Ivory;
        }
        else if (control is ComboBox)
        {
            control.BackColor = Color.Ivory;
        }
    }

    private void ResetFieldColors()
    {
        foreach (Control control in this.Controls)
        {
            if (control is TextBox || control is ComboBox)
            {
                control.BackColor = Color.Ivory;
            }

            if (control.HasChildren)
            {
                ResetChildFieldColors(control);
            }
        }
    }

    private void ResetChildFieldColors(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is TextBox || control is ComboBox)
            {
                control.BackColor = Color.Ivory;
            }

            if (control.HasChildren)
            {
                ResetChildFieldColors(control);
            }
        }
    }

    private void SetPlaceholders()
    {
        txtPublishedYear.PlaceholderText = "e.g., 2025";
        txtEdition.PlaceholderText = "e.g., First Edition, Paperback";
        txtLanuage.PlaceholderText = "e.g., en";
        txtNoOfPages.PlaceholderText = "e.g., 350";
        txtWebsite.PlaceholderText = "https://example.com";
        txtEmail.PlaceholderText = "Contact@Example.com";
        txtTotalCopies.PlaceholderText = "0";
        txtAvailableCopies.PlaceholderText = "0";
    }

    private void LibraryForm_Load(object sender, EventArgs e)
    {
        btnSubmit.Text = BookId == Guid.Empty ? "Add Book" : "Update Book";

        txtISBN.Focus();
        if (BookId != Guid.Empty)
        {
            LoadBookData(BookId);
        }
    }

    private void LoadBookData(Guid bookId)
    {
        try
        {
            var bookService = new BookService();
            var book = bookService.GetBookById(bookId);

            if (book == null)
            {
                MessageBox.Show("Book not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtISBN.Text = book.ISBN;
            txtBookTitle.Text = book.Title;
            txtPublishedYear.Text = book.PublishedYear.ToString();
            txtEdition.Text = book.Edition;
            GenreCombobox.SelectedItem = book.Genre;  
            txtLanuage.Text = book.Language;
            txtNoOfPages.Text = book.NumberOfPages.ToString();
            txtTotalCopies.Text = book.TotalCopies.ToString();
            txtAvailableCopies.Text = book.AvailableCopies.ToString();

            var authorRepo = new LibraryApp.Data.AuthorRepository();
            var author = authorRepo.GetAuthorById(book.AuthorId);
            if (author != null)
            {
                txtFullName.Text = author.FullName;
                txtBiography.Text = author.Biography;
                DobDateTimePicker.Value = author.DateOfBirth;
                txtNationality.Text = author.Nationality;
            }

            var publisherRepo = new LibraryApp.Data.PublisherRepository();
            var publisher = publisherRepo.GetPublisherById(book.PublisherId);
            if (publisher != null)
            {
                txtPublisherName.Text = publisher.Name;
                txtPublisherAddress.Text = publisher.Address;
                txtWebsite.Text = publisher.Website;
                txtEmail.Text = publisher.Email;
            }

            txtCreatedAt.Text = book.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss");
            txtUpdatedAt.Text = book.UpdatedAt.ToString("dd/MM/yyyy HH:mm:ss");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading book data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


}