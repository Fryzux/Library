using LibraryMaterialApp.Models;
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
            
            var formattedName = CapitalizeWords(NewAuthorName);
            var parts = formattedName.Split(' ');
            var firstName = parts[0];
            var lastName = parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : "";

            var newAuthor = new Author { FirstName = firstName, LastName = lastName };

            using var db = new LibraryContext();
            db.Authors.Add(newAuthor);
            db.SaveChanges();

            Authors.Add(newAuthor);
            NewAuthorName = string.Empty;
        }

        private void AddNewGenre(object obj)
        {
            if (string.IsNullOrWhiteSpace(NewGenreName)) return;

            var formattedName = CapitalizeWords(NewGenreName);
            var newGenre = new Genre { Name = formattedName };

            using var db = new LibraryContext();
            db.Genres.Add(newGenre);
            db.SaveChanges();

            Genres.Add(newGenre);
            NewGenreName = string.Empty;
        }

        private void Save(object parameter)
        {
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
