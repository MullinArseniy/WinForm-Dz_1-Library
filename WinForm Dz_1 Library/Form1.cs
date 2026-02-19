using BookStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace WinForm_Dz_1_Library
{
    public partial class Form1 : Form
    {
        private List<Book> books = new List<Book>();
        private List<Author> authors = new List<Author>();
        private List<Genre> genres = new List<Genre>();

        private string booksFilePath = Path.Combine("Data", "Books.txt");
        private string authorsFilePath = Path.Combine("Data", "Authors.txt");
        private string genresFilePath = Path.Combine("Data", "Genres.txt");

        private Book selectedBook;

        public Form1()
        {
            InitializeComponent();
            LoadDataFromFiles();
            SetupDataGridView();
            FillComboBoxes();
            SetupEventHandlers();
        }

        private void LoadDataFromFiles()
        {
            try
            {
                Directory.CreateDirectory("Data");

                // Загрузка авторов
                if (File.Exists(authorsFilePath))
                {
                    string[] authorLines = File.ReadAllLines(authorsFilePath);
                    foreach (string line in authorLines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] parts = line.Split(new string[] { ". " }, StringSplitOptions.None);
                            if (parts.Length >= 2)
                            {
                                Author author = new Author();
                                author.Id = int.Parse(parts[0]);
                                author.Name = parts[1].Trim();
                                authors.Add(author);
                            }
                        }
                    }
                }

                // Загрузка жанров
                if (File.Exists(genresFilePath))
                {
                    string[] genreLines = File.ReadAllLines(genresFilePath);
                    foreach (string line in genreLines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] parts = line.Split(new string[] { ". " }, StringSplitOptions.None);
                            if (parts.Length >= 2)
                            {
                                Genre genre = new Genre();
                                genre.Id = int.Parse(parts[0]);
                                genre.Name = parts[1].Trim();
                                genres.Add(genre);
                            }
                        }
                    }
                }

                // Загрузка книг
                if (File.Exists(booksFilePath))
                {
                    string[] bookLines = File.ReadAllLines(booksFilePath);
                    foreach (string line in bookLines)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] parts = line.Split(new string[] { ". " }, StringSplitOptions.None);
                            if (parts.Length >= 2)
                            {
                                string[] bookData = parts[1].Split(new string[] { ", " }, StringSplitOptions.None);
                                if (bookData.Length >= 4)
                                {
                                    Book book = new Book();
                                    book.Id = int.Parse(parts[0]);
                                    book.Title = bookData[0].Trim();
                                    book.AuthorId = int.Parse(bookData[1]);
                                    book.GenreId = int.Parse(bookData[2]);
                                    book.HasDiscount = (bookData[3].ToLower() == "true");

                                    // Находим имя автора и жанра
                                    book.AuthorName = FindAuthorName(book.AuthorId);
                                    book.GenreName = FindGenreName(book.GenreId);

                                    books.Add(book);
                                }
                            }
                        }
                    }
                }

                // Проверка на пустые списки
                if (authors.Count == 0)
                    MessageBox.Show("Файл Authors.txt не содержит данных или не найден!");

                if (genres.Count == 0)
                    MessageBox.Show("Файл Genres.txt не содержит данных или не найден!");

                if (books.Count == 0)
                    MessageBox.Show("Файл Books.txt не содержит данных или не найден!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }

        private string FindAuthorName(int authorId)
        {
            foreach (Author author in authors)
            {
                if (author.Id == authorId)
                    return author.Name;
            }
            return "Неизвестный автор";
        }

        private string FindGenreName(int genreId)
        {
            foreach (Genre genre in genres)
            {
                if (genre.Id == genreId)
                    return genre.Name;
            }
            return "Неизвестный жанр";
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;

            dataGridView1.Columns.Clear();

            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.DataPropertyName = "Id";
            idColumn.HeaderText = "ID";
            idColumn.Width = 50;

            DataGridViewTextBoxColumn titleColumn = new DataGridViewTextBoxColumn();
            titleColumn.DataPropertyName = "Title";
            titleColumn.HeaderText = "Название";
            titleColumn.Width = 250;

            DataGridViewTextBoxColumn authorColumn = new DataGridViewTextBoxColumn();
            authorColumn.DataPropertyName = "AuthorName";
            authorColumn.HeaderText = "Автор";
            authorColumn.Width = 200;

            DataGridViewTextBoxColumn genreColumn = new DataGridViewTextBoxColumn();
            genreColumn.DataPropertyName = "GenreName";
            genreColumn.HeaderText = "Жанр";
            genreColumn.Width = 180;

            DataGridViewCheckBoxColumn discountColumn = new DataGridViewCheckBoxColumn();
            discountColumn.DataPropertyName = "HasDiscount";
            discountColumn.HeaderText = "Скидка";
            discountColumn.Width = 80;

            dataGridView1.Columns.Add(idColumn);
            dataGridView1.Columns.Add(titleColumn);
            dataGridView1.Columns.Add(authorColumn);
            dataGridView1.Columns.Add(genreColumn);
            dataGridView1.Columns.Add(discountColumn);

            dataGridView1.DataSource = books;
        }

        private void FillComboBoxes()
        {
            cmbAuthorFilter.Items.Clear();
            cmbAuthorFilter.Items.Add("Все авторы");

            List<string> authorNames = new List<string>();
            foreach (Author author in authors)
            {
                authorNames.Add(author.Name);
            }
            authorNames.Sort();

            foreach (string name in authorNames)
            {
                cmbAuthorFilter.Items.Add(name);
            }
            cmbAuthorFilter.SelectedIndex = 0;

            cmbGenreFilter.Items.Clear();
            cmbGenreFilter.Items.Add("Все жанры");

            List<string> genreNames = new List<string>();
            foreach (Genre genre in genres)
            {
                genreNames.Add(genre.Name);
            }
            genreNames.Sort();

            foreach (string name in genreNames)
            {
                cmbGenreFilter.Items.Add(name);
            }
            cmbGenreFilter.SelectedIndex = 0;
        }

        private void SetupEventHandlers()
        {
            добавитьToolStripMenuItem.Click += ДобавитьToolStripMenuItem_Click;
            изменитьToolStripMenuItem.Click += ИзменитьToolStripMenuItem_Click;
            удалитьToolStripMenuItem.Click += УдалитьToolStripMenuItem_Click;
            выйтиToolStripMenuItem.Click += ВыйтиToolStripMenuItem_Click;

            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            cmbAuthorFilter.SelectedIndexChanged += FilterChanged;
            cmbGenreFilter.SelectedIndexChanged += FilterChanged;
        }

        private void ApplyFilters()
        {
            List<Book> filteredBooks = new List<Book>();

            foreach (Book book in books)
            {
                bool authorMatch = true;
                bool genreMatch = true;

                if (cmbAuthorFilter.SelectedIndex > 0)
                {
                    string selectedAuthor = cmbAuthorFilter.SelectedItem.ToString();
                    if (book.AuthorName != selectedAuthor)
                        authorMatch = false;
                }

                if (cmbGenreFilter.SelectedIndex > 0)
                {
                    string selectedGenre = cmbGenreFilter.SelectedItem.ToString();
                    if (book.GenreName != selectedGenre)
                        genreMatch = false;
                }

                if (authorMatch && genreMatch)
                {
                    filteredBooks.Add(book);
                }
            }

            filteredBooks.Sort((b1, b2) => b1.Title.CompareTo(b2.Title));

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filteredBooks;
        }

        private void DisplayBookInfo(Book book)
        {
            if (book != null)
            {
                txtTitle.Text = book.Title;
                txtAuthor.Text = book.AuthorName;
                txtGenre.Text = book.GenreName;
                rbDiscountYes.Checked = book.HasDiscount;
                rbDiscountNo.Checked = !book.HasDiscount;
            }
            else
            {
                txtTitle.Text = "";
                txtAuthor.Text = "";
                txtGenre.Text = "";
                rbDiscountYes.Checked = false;
                rbDiscountNo.Checked = true;
            }
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                selectedBook = (Book)dataGridView1.SelectedRows[0].DataBoundItem;
                DisplayBookInfo(selectedBook);
            }
            else
            {
                selectedBook = null;
                DisplayBookInfo(null);
            }
        }

        private void ДобавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (authors.Count == 0 || genres.Count == 0)
            {
                MessageBox.Show("Нет авторов или жанров для добавления книги!");
                return;
            }

            BookEditForm editForm = new BookEditForm(authors, genres);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                Book newBook = editForm.Book;

                int maxId = 0;
                foreach (Book book in books)
                {
                    if (book.Id > maxId)
                        maxId = book.Id;
                }
                newBook.Id = maxId + 1;

                newBook.AuthorName = FindAuthorName(newBook.AuthorId);
                newBook.GenreName = FindGenreName(newBook.GenreId);

                books.Add(newBook);
                ApplyFilters();

                MessageBox.Show("Книга добавлена!");
            }
        }

        private void ИзменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу!");
                return;
            }

            BookEditForm editForm = new BookEditForm(authors, genres, selectedBook);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                selectedBook.AuthorName = FindAuthorName(selectedBook.AuthorId);
                selectedBook.GenreName = FindGenreName(selectedBook.GenreId);

                ApplyFilters();
                DisplayBookInfo(selectedBook);

                MessageBox.Show("Книга изменена!");
            }
        }

        private void УдалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectedBook == null)
            {
                MessageBox.Show("Выберите книгу!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить книгу '" + selectedBook.Title + "'?",
                "Подтверждение",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                books.Remove(selectedBook);
                selectedBook = null;
                ApplyFilters();
                DisplayBookInfo(null);

                MessageBox.Show("Книга удалена!");
            }
        }

        private void ВыйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}