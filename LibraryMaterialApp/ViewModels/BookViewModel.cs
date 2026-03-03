using LibraryMaterialApp.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace LibraryMaterialApp.ViewModels
{
    public class BookViewModel : INotifyPropertyChanged
    {
        public Book Book { get; set; }
        public ObservableCollection<Author> Authors { get; set; }
        public ObservableCollection<Genre> Genres { get; set; }

        public ObservableCollection<Author> SelectedAuthors { get; set; } = new();
        public ObservableCollection<Genre> SelectedGenres { get; set; } = new();

        private string newAuthorName;
        public string NewAuthorName
        {
            get => newAuthorName;
            set { newAuthorName = value; OnPropertyChanged(); }
        }

        private string newGenreName;
        public string NewGenreName
        {
            get => newGenreName;
            set { newGenreName = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand AddNewAuthorCommand { get; }
        public ICommand AddNewGenreCommand { get; }

        public BookViewModel(Book book)
        {
            Book = book;
            using var db = new LibraryContext();
            Authors = new ObservableCollection<Author>(db.Authors.ToList());
            Genres = new ObservableCollection<Genre>(db.Genres.ToList());

            if (book.Authors != null)
                foreach(var a in book.Authors)
                    SelectedAuthors.Add(Authors.FirstOrDefault(x => x.Id == a.Id) ?? a);

            if (book.Genres != null)
                foreach(var g in book.Genres)
                    SelectedGenres.Add(Genres.FirstOrDefault(x => x.Id == g.Id) ?? g);

            SaveCommand = new RelayCommand(Save);
            AddNewAuthorCommand = new RelayCommand(AddNewAuthor);
            AddNewGenreCommand = new RelayCommand(AddNewGenre);
        }

        private string CapitalizeWords(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            var words = input.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpper(words[i][0]) + (words[i].Length > 1 ? words[i].Substring(1).ToLower() : "");
                }
            }
            return string.Join(" ", words);
        }

        private void AddNewAuthor(object obj)
        {
            if (string.IsNullOrWhiteSpace(NewAuthorName)) return;
            
            var formattedName = CapitalizeWords(NewAuthorName.Trim());
            var parts = formattedName.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
            
            if (parts.Length < 2)
            {
                MessageBox.Show("Пожалуйста, введите Имя и Фамилию автора через пробел.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var firstName = parts[0];
            var lastName = string.Join(" ", parts.Skip(1));

            using var db = new LibraryContext();
            
            // Check if author already exists
            if (db.Authors.Any(a => a.FirstName.ToLower() == firstName.ToLower() && a.LastName.ToLower() == lastName.ToLower()))
            {
                MessageBox.Show("Такой автор уже существует в базе!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newAuthor = new Author { FirstName = firstName, LastName = lastName };

            db.Authors.Add(newAuthor);
            db.SaveChanges();

            Authors.Add(newAuthor);
            NewAuthorName = string.Empty;
            
            MessageBox.Show($"Автор {firstName} {lastName} успешно добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AddNewGenre(object obj)
        {
            if (string.IsNullOrWhiteSpace(NewGenreName)) return;

            var formattedName = CapitalizeWords(NewGenreName.Trim());
            
            using var db = new LibraryContext();
            
            if (db.Genres.Any(g => g.Name.ToLower() == formattedName.ToLower()))
            {
                MessageBox.Show("Такой жанр уже существует в базе!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newGenre = new Genre { Name = formattedName };

            db.Genres.Add(newGenre);
            db.SaveChanges();

            Genres.Add(newGenre);
            NewGenreName = string.Empty;
            
            MessageBox.Show($"Жанр «{formattedName}» успешно добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Save(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Book.Title))
            {
                MessageBox.Show("Название книги не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var title = Book.Title.Trim();
            if (title.Length > 0)
            {
                Book.Title = char.ToUpper(title[0]) + (title.Length > 1 ? title.Substring(1).ToLower() : "");
            }

            if (SelectedAuthors.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы одного автора из списка!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedGenres.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы один жанр из списка!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Book.PublishYear <= 0 || Book.PublishYear > DateTime.Now.Year)
            {
                MessageBox.Show($"Год издания должен быть от 1 до {DateTime.Now.Year}!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (parameter is Window window)
            {
                window.DialogResult = true;
                window.Close();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
