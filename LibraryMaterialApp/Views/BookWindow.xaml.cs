using LibraryMaterialApp.Models;
using LibraryMaterialApp.ViewModels;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace LibraryMaterialApp.Views
{
    public partial class BookWindow : Window
    {
        public BookWindow()
        {
            InitializeComponent();
            Loaded += BookWindow_Loaded;
        }

        private void BookWindow_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is BookViewModel vm)
            {
                // Выделяем уже добавленных авторов
                foreach (var author in vm.SelectedAuthors)
                {
                    AuthorsList.SelectedItems.Add(author);
                }
                // Выделяем уже добавленные жанры
                foreach (var genre in vm.SelectedGenres)
                {
                    GenresList.SelectedItems.Add(genre);
                }

                vm.Authors.CollectionChanged += (s, ev) =>
                {
                    if (ev.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add && ev.NewItems != null)
                    {
                        foreach (var newItem in ev.NewItems)
                        {
                            AuthorsList.SelectedItems.Add(newItem);
                            AuthorsList.ScrollIntoView(newItem);
                        }
                    }
                };

                vm.Genres.CollectionChanged += (s, ev) =>
                {
                    if (ev.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add && ev.NewItems != null)
                    {
                        foreach (var newItem in ev.NewItems)
                        {
                            GenresList.SelectedItems.Add(newItem);
                            GenresList.ScrollIntoView(newItem);
                        }
                    }
                };
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is BookViewModel vm)
            {
                if (string.IsNullOrWhiteSpace(vm.Book.Title))
                {
                    MessageBox.Show("Название книги не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var title = vm.Book.Title.Trim();
                if (title.Length > 0)
                {
                    vm.Book.Title = char.ToUpper(title[0]) + (title.Length > 1 ? title.Substring(1).ToLower() : "");
                }

                vm.SelectedAuthors.Clear();
                foreach (Author author in AuthorsList.SelectedItems)
                {
                    vm.SelectedAuthors.Add(author);
                }

                if (vm.SelectedAuthors.Count == 0)
                {
                    MessageBox.Show("Пожалуйста, выберите хотя бы одного автора из списка!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                vm.SelectedGenres.Clear();
                foreach (Genre genre in GenresList.SelectedItems)
                {
                    vm.SelectedGenres.Add(genre);
                }

                if (vm.SelectedGenres.Count == 0)
                {
                    MessageBox.Show("Пожалуйста, выберите хотя бы один жанр из списка!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (vm.Book.PublishYear <= 0 || vm.Book.PublishYear > System.DateTime.Now.Year)
                {
                    MessageBox.Show($"Год издания должен быть от 1 до {System.DateTime.Now.Year}!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                this.DialogResult = true;
                this.Close();
            }
        }

        private void TitleValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем только буквы (любого алфавита) и пробелы
            Regex regex = new Regex("[^\\p{L} ]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void TitleTextBoxPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                Regex regex = new Regex("[^\\p{L} ]+");
                if (regex.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void IsbnValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9-Xx]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void TextBoxPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                System.Windows.Controls.TextBox textBox = sender as System.Windows.Controls.TextBox;
                
                if (textBox != null)
                {
                    bool isIsbnField = textBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty)?.ParentBinding?.Path?.Path == "Book.ISBN";
                    string pattern = isIsbnField ? "[^0-9-Xx]+" : "[^0-9]+";
                    
                    Regex regex = new Regex(pattern);
                    if (regex.IsMatch(text))
                    {
                        e.CancelCommand();
                    }
                }
            }
            else
            {
                e.CancelCommand();
            }
        }
    }
}
