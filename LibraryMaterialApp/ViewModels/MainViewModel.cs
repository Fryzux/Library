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

        public ObservableCollection<Author> Authors { get; set; } = new();
        public ObservableCollection<Genre> Genres { get; set; } = new();

        private Book selectedBook;
        public Book SelectedBook
        {
            get => selectedBook;
            set { selectedBook = value; OnPropertyChanged(); }
        }

        private Author selectedAuthorFilter;
        public Author SelectedAuthorFilter
        {
            get => selectedAuthorFilter;
            set
            {
                selectedAuthorFilter = value;
                OnPropertyChanged();
                UpdateSearch();
            }
        }

        private Genre selectedGenreFilter;
        public Genre SelectedGenreFilter
        {
            get => selectedGenreFilter;
            set
            {
                selectedGenreFilter = value;
                OnPropertyChanged();
                UpdateSearch();
            }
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
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public MainViewModel()
        {
            using var db = new LibraryContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            SeedData(db);

            AddCommand = new RelayCommand(AddBook);
            EditCommand = new RelayCommand(EditBook);
            DeleteCommand = new RelayCommand(DeleteBook);
            ClearFiltersCommand = new RelayCommand(ClearFilters);

            LoadFilters();
            LoadBooks();
        }

        private void SeedData(LibraryContext db)
        {
            if (!db.Authors.Any())
            {
                var a1 = new Author { FirstName = "Лев", LastName = "Толстой" };
                var a2 = new Author { FirstName = "Федор", LastName = "Достоевский" };
                var a3 = new Author { FirstName = "Джордж", LastName = "Оруэлл" };
                var a4 = new Author { FirstName = "Эрих Мария", LastName = "Ремарк" };
                var a5 = new Author { FirstName = "Стивен", LastName = "Кинг" };
                db.Authors.AddRange(a1, a2, a3, a4, a5);
                
                var g1 = new Genre { Name = "Классика" };
                var g2 = new Genre { Name = "Роман" };
                var g3 = new Genre { Name = "Антиутопия" };
                var g4 = new Genre { Name = "Ужасы" };
                var g5 = new Genre { Name = "Философия" };
                
                // Дополнительные жанры
                var g6 = new Genre { Name = "Детектив" };
                var g7 = new Genre { Name = "Фантастика" };
                var g8 = new Genre { Name = "Биография" };
                var g9 = new Genre { Name = "Научпоп" };
                var g10 = new Genre { Name = "Триллер" };
                var g11 = new Genre { Name = "Комедия" };
                var g12 = new Genre { Name = "Поэзия" };

                db.Genres.AddRange(g1, g2, g3, g4, g5, g6, g7, g8, g9, g10, g11, g12);
                
                db.Books.Add(new Book { Title = "Война и мир", Authors = new[] { a1 }, Genres = new[] { g1, g2 }, PublishYear = 1869, QuantityInStock = 5, ISBN = "111-1" });
                db.Books.Add(new Book { Title = "Преступление и наказание", Authors = new[] { a2 }, Genres = new[] { g1, g5, g10 }, PublishYear = 1866, QuantityInStock = 3, ISBN = "222-2" });
                db.Books.Add(new Book { Title = "1984", Authors = new[] { a3 }, Genres = new[] { g3, g2, g7 }, PublishYear = 1949, QuantityInStock = 12, ISBN = "333-3" });
                db.Books.Add(new Book { Title = "Три товарища", Authors = new[] { a4 }, Genres = new[] { g2 }, PublishYear = 1936, QuantityInStock = 7, ISBN = "444-4" });
                db.Books.Add(new Book { Title = "Оно", Authors = new[] { a5 }, Genres = new[] { g4, g10 }, PublishYear = 1986, QuantityInStock = 2, ISBN = "555-5" });
                db.Books.Add(new Book { Title = "Идиот", Authors = new[] { a2 }, Genres = new[] { g1, g2, g5 }, PublishYear = 1869, QuantityInStock = 4, ISBN = "666-6" });
                db.Books.Add(new Book { Title = "Анна Каренина", Authors = new[] { a1 }, Genres = new[] { g1, g2 }, PublishYear = 1878, QuantityInStock = 6, ISBN = "777-7" });
                db.Books.Add(new Book { Title = "На Западном фронте без перемен", Authors = new[] { a4 }, Genres = new[] { g2 }, PublishYear = 1929, QuantityInStock = 9, ISBN = "888-8" });
                db.Books.Add(new Book { Title = "Сияние", Authors = new[] { a5 }, Genres = new[] { g4, g10 }, PublishYear = 1977, QuantityInStock = 1, ISBN = "999-9" });
                db.Books.Add(new Book { Title = "Скотный двор", Authors = new[] { a3 }, Genres = new[] { g3 }, PublishYear = 1945, QuantityInStock = 8, ISBN = "000-0" });
                // Книга с несколькими авторами для теста
                db.Books.Add(new Book { Title = "Сборник классики и ужасов", Authors = new[] { a1, a5 }, Genres = new[] { g1, g4 }, PublishYear = 2024, QuantityInStock = 10, ISBN = "123-987" });
                
                db.SaveChanges();
            }
        }

        private void LoadFilters()
        {
            using var db = new LibraryContext();
            Authors = new ObservableCollection<Author>(db.Authors.ToList());
            Genres = new ObservableCollection<Genre>(db.Genres.ToList());
            OnPropertyChanged(nameof(Authors));
            OnPropertyChanged(nameof(Genres));
        }

        private void LoadBooks()
        {
            using var db = new LibraryContext();
            var allBooks = db.Books.Include(b => b.Authors).Include(b => b.Genres).ToList();
            Books = new ObservableCollection<Book>(allBooks);
            OnPropertyChanged(nameof(Books));
        }

        private void UpdateSearch()
        {
            using var db = new LibraryContext();

            var query = db.Books.Include(b => b.Authors).Include(b => b.Genres).AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                // Убираем лишние пробелы из поиска (оставляем только по одному пробелу между словами)
                string safeSearchText = string.Join(" ", SearchText.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries));
                query = query.Where(b => b.Title.Contains(safeSearchText));
            }

            if (SelectedAuthorFilter != null)
                query = query.Where(b => b.Authors.Any(a => a.Id == SelectedAuthorFilter.Id));

            if (SelectedGenreFilter != null)
                query = query.Where(b => b.Genres.Any(g => g.Id == SelectedGenreFilter.Id));

            var filtered = query.ToList();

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

        private void ClearFilters(object obj)
        {
            SearchText = string.Empty;
            SelectedAuthorFilter = null;
            SelectedGenreFilter = null;
        }

        private void AddBook(object obj)
        {
            var newBook = new Book { Title = "", PublishYear = 2024 };
            var vm = new BookViewModel(newBook);
            var window = new Views.BookWindow { DataContext = vm };

            if (window.ShowDialog() == true)
            {
                using var db = new LibraryContext();
                
                string titleLower = newBook.Title?.Trim().ToLower() ?? "";
                string isbnTrimmed = newBook.ISBN?.Trim();
                
                bool isDuplicate = db.Books.Any(b => b.Title.ToLower() == titleLower && b.PublishYear == newBook.PublishYear);
                
                if (!string.IsNullOrWhiteSpace(isbnTrimmed))
                {
                     isDuplicate = isDuplicate || db.Books.Any(b => b.ISBN == isbnTrimmed);
                }

                if (isDuplicate)
                {
                    System.Windows.MessageBox.Show("Такая книга уже существует в библиотеке!", "Внимание", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                foreach (var author in vm.SelectedAuthors)
                    db.Entry(author).State = EntityState.Unchanged;
                foreach (var genre in vm.SelectedGenres)
                    db.Entry(genre).State = EntityState.Unchanged;

                newBook.Authors = vm.SelectedAuthors.ToList();
                newBook.Genres = vm.SelectedGenres.ToList();
                
                db.Books.Add(newBook);
                db.SaveChanges();
                LoadBooks();
            }
        }

        private void EditBook(object obj)
        {
            if (SelectedBook == null) return;
            
            using var dbContext = new LibraryContext();
            var trackedBook = dbContext.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .FirstOrDefault(b => b.Id == SelectedBook.Id);

            if (trackedBook == null) return;

            var vm = new BookViewModel(trackedBook);
            var window = new Views.BookWindow { DataContext = vm };

            if (window.ShowDialog() == true)
            {
                string titleLower = trackedBook.Title?.Trim().ToLower() ?? "";
                string isbnTrimmed = trackedBook.ISBN?.Trim();
                
                bool isDuplicate = dbContext.Books.Any(b => b.Id != trackedBook.Id && b.Title.ToLower() == titleLower && b.PublishYear == trackedBook.PublishYear);
                
                if (!string.IsNullOrWhiteSpace(isbnTrimmed))
                {
                     isDuplicate = isDuplicate || dbContext.Books.Any(b => b.Id != trackedBook.Id && b.ISBN == isbnTrimmed);
                }

                if (isDuplicate)
                {
                    System.Windows.MessageBox.Show("Такая книга уже существует в библиотеке!", "Внимание", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                trackedBook.Authors.Clear();
                foreach (var author in vm.SelectedAuthors)
                {
                    dbContext.Entry(author).State = EntityState.Unchanged;
                    trackedBook.Authors.Add(author);
                }

                trackedBook.Genres.Clear();
                foreach (var genre in vm.SelectedGenres)
                {
                    dbContext.Entry(genre).State = EntityState.Unchanged;
                    trackedBook.Genres.Add(genre);
                }

                dbContext.SaveChanges();
                LoadBooks();
            }
        }

        private void DeleteBook(object obj)
        {
            if (SelectedBook == null) return;

            var result = System.Windows.MessageBox.Show(
                $"Вы уверены, что хотите удалить книгу «{SelectedBook.Title}»?",
                "Подтверждение удаления",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                using var db = new LibraryContext();
                var book = db.Books.Find(SelectedBook.Id);
                if (book != null)
                {
                    db.Books.Remove(book);
                    db.SaveChanges();
                }
                LoadBooks();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        private readonly System.Action<object> execute;
        private readonly System.Func<object, bool> canExecute;

        public RelayCommand(System.Action<object> execute, System.Func<object, bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public event System.EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => canExecute == null || canExecute(parameter);
        public void Execute(object parameter) => execute(parameter);
    }
}
