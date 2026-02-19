using BookStore;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinForm_Dz_1_Library
{
    public partial class BookEditForm : Form
    {
        public Book Book { get; private set; }

        private List<Author> authors;
        private List<Genre> genres;
        private bool isEditMode;

        public BookEditForm(List<Author> authors, List<Genre> genres)
        {
            InitializeComponent();
            this.authors = authors;
            this.genres = genres;
            this.Text = "Добавление книги";

            this.btnSave.Click += BtnSave_Click;
            this.btnCancel.Click += BtnCancel_Click;

            LoadComboBoxes();
        }

        public BookEditForm(List<Author> authors, List<Genre> genres, Book bookToEdit)
            : this(authors, genres)
        {
            this.isEditMode = true;
            this.Book = bookToEdit;
            this.Text = "Редактирование книги";
            LoadBookData();
        }

        private void LoadComboBoxes()
        {
            foreach (Author author in authors)
                cmbAuthor.Items.Add(author.Name);

            foreach (Genre genre in genres)
                cmbGenre.Items.Add(genre.Name);

            if (cmbAuthor.Items.Count > 0 && !isEditMode)
                cmbAuthor.SelectedIndex = 0;

            if (cmbGenre.Items.Count > 0 && !isEditMode)
                cmbGenre.SelectedIndex = 0;
        }

        private void LoadBookData()
        {
            txtTitle.Text = Book.Title;

            for (int i = 0; i < authors.Count; i++)
            {
                if (authors[i].Id == Book.AuthorId)
                {
                    cmbAuthor.SelectedIndex = i;
                    break;
                }
            }

            for (int i = 0; i < genres.Count; i++)
            {
                if (genres[i].Id == Book.GenreId)
                {
                    cmbGenre.SelectedIndex = i;
                    break;
                }
            }

            rbDiscountYes.Checked = Book.HasDiscount;
            rbDiscountNo.Checked = !Book.HasDiscount;
        }

        private bool CheckData()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название!");
                txtTitle.Focus();
                return false;
            }

            if (cmbAuthor.SelectedIndex < 0 || cmbGenre.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите автора и жанр!");
                return false;
            }

            return true;
        }

        private void SaveData()
        {
            if (!CheckData())
            {
                this.DialogResult = DialogResult.None;
                return;
            }

            Author selectedAuthor = authors[cmbAuthor.SelectedIndex];
            Genre selectedGenre = genres[cmbGenre.SelectedIndex];

            if (isEditMode && Book != null)
            {
                Book.Title = txtTitle.Text.Trim();
                Book.AuthorId = selectedAuthor.Id;
                Book.GenreId = selectedGenre.Id;
                Book.HasDiscount = rbDiscountYes.Checked;
                Book.AuthorName = selectedAuthor.Name;
                Book.GenreName = selectedGenre.Name;
            }
            else
            {
                Book = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    AuthorId = selectedAuthor.Id,
                    GenreId = selectedGenre.Id,
                    HasDiscount = rbDiscountYes.Checked,
                    AuthorName = selectedAuthor.Name,
                    GenreName = selectedGenre.Name
                };
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e) => SaveData();

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}