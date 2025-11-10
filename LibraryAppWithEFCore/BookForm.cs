using LibraryAppCodeFirst.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryAppWithEFCore
{
    public partial class BookForm : Form
    {
        private Guid BookId { get; set; } = Guid.Empty;
        private readonly BookService _bookService;
        public BookForm(BookService bookService)
        {
            InitializeComponent();
            _bookService = bookService;
        }

        private async Task GetBooksAsync()
        {
            var booksList = await _bookService.GetAllBooksAsync();
            dataGridView1.DataSource = booksList;

            dataGridView1.Columns["BookId"].Visible = false;
            dataGridView1.Columns["Title"].Width = 180;
            dataGridView1.Columns["ISBN"].Width = 120;
            dataGridView1.Columns["Edition"].Width = 200;
            dataGridView1.Columns["Genre"].Width = 100;
            dataGridView1.Columns["Language"].Width = 100;
            dataGridView1.Columns["PublishedYear"].Width = 130;
            dataGridView1.Columns["NumberOfPages"].Width = 150;
            dataGridView1.Columns["TotalCopies"].Width = 150;
            dataGridView1.Columns["AvailableCopies"].Width = 150;
            dataGridView1.Columns["AuthorName"].Width = 200;
            dataGridView1.Columns["AuthorNationality"].Width = 120;
            dataGridView1.Columns["PublisherName"].Width = 180;
            dataGridView1.Columns["PublisherAddress"].Width = 200;
            dataGridView1.Columns["PublisherEmail"].Width = 200;
            dataGridView1.Columns["PublisherWebsite"].Width = 230;
        }
        private async void btnAdd_Click_1(object sender, EventArgs e)
        {

            LibraryForm libraryForm = new LibraryForm(_bookService);
            libraryForm.ShowDialog();
            await GetBooksAsync();
        }

        private async void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (BookId == Guid.Empty)
            {
                MessageBox.Show("Please select a book to edit by double-clicking on it in the list.", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LibraryForm libraryForm = new LibraryForm(_bookService);
            libraryForm.BookId = BookId;
            libraryForm.ShowDialog();
            await GetBooksAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (BookId == Guid.Empty)
            {
                MessageBox.Show("Please select a book to delete by double-clicking on it in the list.", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete the selected book?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var booksList = await _bookService.GetAllBooksAsync();
                await _bookService.DeleteBookAsync(BookId);
                MessageBox.Show("Book deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await GetBooksAsync();
                BookId = Guid.Empty;
            }
        }

        private void dataGridView1_CellMouseDoubleClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            var rowIndex = e.RowIndex;
            if (rowIndex < 0) return;
            BookId = (Guid)dataGridView1.Rows[rowIndex].Cells["BookId"].Value;
        }

        private async void BookForm_Load_1(object sender, EventArgs e)
        {
            await GetBooksAsync();
        }
    }
}
