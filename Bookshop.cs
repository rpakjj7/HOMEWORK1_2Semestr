using ClassAuthor;
using ClassBook;
using ClassGenre;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HOMEWORK1
{
    public partial class BookShop : Form
    {
        List<Author> authors;
        List<Book> books;
        List<Genre> genres;

        public List<Book> GetBook(string filename)
        {
            List<Book> books = new List<Book>();
            // Чтение всех строк из файла
            string[] fullText = File.ReadAllLines(filename);

            // Перебор всех строк из файла
            foreach (var line in fullText)
            {
                var parts = line.Split(',');

                books.Add(new Book
                {
                    Name = parts[0],
                    AuthorId = int.Parse(parts[1]),
                    GenreId = int.Parse(parts[2]),
                    Discount = bool.Parse(parts[3])
                });

            }
            return books;
        }


        public List<Author> GetAuthors(string filename)
        {
            // Чтение всех строк из файла
            string[] fullText = File.ReadAllLines(filename);

            List<Author> authors = new List<Author>();

            foreach (var line in fullText)
            {
                var parts = line.Split('.');
                authors.Add(new Author
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1]
                });
            }
            return authors;

        }

        public List<Genre> GetGenres(string filename)
        {
            // Чтение всех строк из файла
            string[] fullText = File.ReadAllLines(filename);

            List<Genre> genres = new List<Genre>();

            foreach (var line in fullText)
            {
                var parts = line.Split('.');
                genres.Add(new Genre
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[1]
                });
            }
            return genres;

        }
        private void ApplyFilters()
        {
            List<Book> filtered = new List<Book>(books);

            // фильтр по автору
            if (cmbBoxAuthorFilter.SelectedItem is Author author)
            {
                filtered = filtered.Where(b => b.AuthorId == author.Id).ToList();
            }

            // фильтр по жанру
            if (cmbboxGenreFilter.SelectedItem is Genre genre)
            {
                filtered = filtered.Where(b => b.GenreId == genre.Id).ToList();
            }

            MainGrid.DataSource = null;
            MainGrid.DataSource = filtered;

            FillAuthorColumn();
        }

        // Данный метод заполняет колонку с именем автора
        private void FillAuthorColumn()
        {
            foreach (DataGridViewRow row in MainGrid.Rows)
            {
                if (row.DataBoundItem is Book book)
                {
                    Author author = authors.Find(a => a.Id == book.AuthorId);
                    row.Cells["AuthorName"].Value = author != null ? author.Name : "";
                }
            }
        }
        public BookShop()
        {
            InitializeComponent();
        }

        private void BookShop_Load(object sender, EventArgs e)
        {
            books = GetBook(@"C:\Users\Admin\source\repos\HOMEWORK1\Txts\Books.txt");
            authors = GetAuthors(@"C:\Users\Admin\source\repos\HOMEWORK1\Txts\Authors.txt");
            genres = GetGenres(@"C:\Users\Admin\source\repos\HOMEWORK1\Txts\Genres.txt");
            MainGrid.DataSource = books;
           
            
            foreach (DataGridViewRow row in MainGrid.Rows)
            {
                if (row.DataBoundItem is Book book)
                {
                    var author = authors.FirstOrDefault(a => a.Id == book.AuthorId);
                    row.Cells["AuthorName"].Value = author?.Name;
                }
            }

            MainGrid.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Author",
                Name = "AuthorName"
            });


            // авторы
            cmbBoxAuthorFilter.DataSource = authors.ToList();
            cmbBoxAuthorFilter.DisplayMember = "Name";
            cmbBoxAuthorFilter.ValueMember = "Id";
            cmbBoxAuthorFilter.SelectedIndex = -1; 

            // жанры
            cmbboxGenreFilter.DataSource = genres.ToList();
            cmbboxGenreFilter.DisplayMember = "Name";
            cmbboxGenreFilter.ValueMember = "Id";
            cmbboxGenreFilter.SelectedIndex = -1;
        }

        public void MainGrid_Load(object sender, EventArgs e)
        {

        }

        // Событие, при котором будут показываться в комбобоксах и тп информация о книге
        private void MainGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            

            var book = (Book)MainGrid.Rows[e.RowIndex].DataBoundItem;

            // название
            txtboxName.Text = book.Name;

            // автор (через список authors)
            var author = authors.FirstOrDefault(a => a.Id == book.AuthorId);
            txtboxAuthorName.Text = author?.Name;

            // жанр
            cmbboxGenreFilter.SelectedValue = book.GenreId;

            // скидка
            rdBtnWithDisc.Checked = book.Discount;
            rdBtnWithoutDisc.Checked = !book.Discount;

            cmbboxGenreFilter.SelectedValue = book.GenreId;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
        }

       
        //События, при которых применяются фильтры
        private void cmbboxGenreFilter_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbBoxAuthorFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}