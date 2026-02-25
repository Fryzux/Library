using LibraryMaterialApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LibraryMaterialApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Book> Books { get; set; } = new();
        public ObservableCollection<string> Suggestions { get; set; } = new();

        private Book selectedBook;
        public Book SelectedBook
        {
            get => selectedBook;
            set { selectedBook = value; OnPropertyChanged(); }
        }

        private string searchText;
        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
                UpdateSearch();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }

        public MainViewModel()
        {
            using var db = new LibraryContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            AddCommand = new RelayCommand(AddBook);
            DeleteCommand = new RelayCommand(DeleteBook);
            SaveCommand = new RelayCommand(SaveEdit);

            LoadBooks();
        }

        private void LoadBooks()
        {
            using var db = new LibraryContext();
            Books = new ObservableCollection<Book>(db.Books.ToList());
            OnPropertyChanged(nameof(Books));
        }

        private void UpdateSearch()
        {
            using var db = new LibraryContext();

            var filtered = db.Books
                .Where(b => b.Title.Contains(SearchText ?? ""))
                .ToList();

            Books = new ObservableCollection<Book>(filtered);
            OnPropertyChanged(nameof(Books));

            Suggestions = new ObservableCollection<string>(
                db.Books
                  .Where(b => b.Title.StartsWith(SearchText ?? ""))
                  .Select(b => b.Title)
                  .Distinct()
                  .ToList());

            OnPropertyChanged(nameof(Suggestions));
        }

        private void AddBook(object obj)
        {
            var newBook = new Book { Title = "Новая книга", PublishYear = 2024 };
            using var db = new LibraryContext();
            db.Books.Add(newBook);
            db.SaveChanges();
            LoadBooks();
        }

        private void DeleteBook(object obj)
        {
            if (SelectedBook == null) return;
            using var db = new LibraryContext();
            var book = db.Books.Find(SelectedBook.Id);
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }
            LoadBooks();
        }

        private void SaveEdit(object obj)
        {
            if (SelectedBook == null) return;
            using var db = new LibraryContext();
            db.Books.Update(SelectedBook);
            db.SaveChanges();
            LoadBooks();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        private readonly System.Action<object> execute;
        public RelayCommand(System.Action<object> execute) => this.execute = execute;
        public event System.EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => execute(parameter);
    }
}
