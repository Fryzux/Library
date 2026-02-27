using LibraryMaterialApp.Models;
using LibraryMaterialApp.ViewModels;
using System.Windows;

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
                vm.SelectedAuthors.Clear();
                foreach (Author author in AuthorsList.SelectedItems)
                {
                    vm.SelectedAuthors.Add(author);
                }

                vm.SelectedGenres.Clear();
                foreach (Genre genre in GenresList.SelectedItems)
                {
                    vm.SelectedGenres.Add(genre);
                }

                this.DialogResult = true;
                this.Close();
            }
        }
    }
}
