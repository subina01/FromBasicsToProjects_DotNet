using LibraryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class BookForm : Form
    {
        private Guid BookId { get; set; } = Guid.Empty;
        public BookForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            LibraryForm libraryForm = new LibraryForm();
            libraryForm.ShowDialog();
            GetBooks();
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            GetBooks();
        }

        private void GetBooks()
        {
            var bookService = new BookService();
            var booksList = bookService.GetAllBooks();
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var rowIndex = e.RowIndex;
            if (rowIndex < 0) return; 
            BookId = (Guid)dataGridView1.Rows[rowIndex].Cells["BookId"].Value;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (BookId == Guid.Empty)
            {
                MessageBox.Show("Please select a book to delete by double-clicking on it in the list.", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Are you sure you want to delete the selected book?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var bookService = new BookService();
                bookService.DeleteBook(BookId);
                MessageBox.Show("Book deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GetBooks();
                BookId = Guid.Empty; 
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (BookId == Guid.Empty)
            {
                MessageBox.Show("Please select a book to edit by double-clicking on it in the list.", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LibraryForm libraryForm = new LibraryForm();
             libraryForm.BookId = BookId;
            libraryForm.ShowDialog();
            GetBooks();

        }
    }
}
