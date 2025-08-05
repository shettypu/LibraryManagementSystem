using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MTPuneetShetty;

namespace MTPuneetShetty
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<LibraryItem> libraryItems = new ObservableCollection<LibraryItem>();

        public MainWindow()
        {
            InitializeComponent();
            addLB.ItemsSource = libraryItems;
            borrowReturnLB.ItemsSource = libraryItems.Where(x => x is IBorrowable b && b.IsBorrowed).ToList();
            searchLB.ItemsSource = null;
        }
        private void ItemTypeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ItemTypeCB.SelectedItem is ComboBoxItem selectedItem)
            {
                if (selectedItem.Content.ToString() == "Book")
                {
                    lblPagesOrIssue.Content = "Pages:";
                }
                else if (selectedItem.Content.ToString() == "Magazine")
                {
                    lblPagesOrIssue.Content = "Issue:";
                }
            }
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string title = BookTitleTB.Text.Trim();
            string author = TB1.Text.Trim();
            string yearText = TB2.Text.Trim();
            string isbn = TB3.Text.Trim();
            string? type = (ItemTypeCB.SelectedItem as ComboBoxItem)?.Content?.ToString();
            string pagesOrIssue = PagesOrIssueTB.Text.Trim();

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Title field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(author))
            {
                MessageBox.Show("Author field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(yearText))
            {
                MessageBox.Show("Year field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("ISBN field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(type))
            {
                MessageBox.Show("Type must be selected.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrEmpty(pagesOrIssue))
            {
                MessageBox.Show($"{(type == "Book" ? "Pages" : "Issue Number")} field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(yearText, out int year))
            {
                MessageBox.Show("Year field must be a valid number.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(pagesOrIssue, out int pagesOrIssueNumber))
            {
                MessageBox.Show($"{(type == "Book" ? "Pages" : "Issue Number")} field must be a valid number.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LibraryItem? item = null;
            if (type == "Book")
            {
                item = new BorrowableBook
                {
                    Title = title,
                    Author = author,
                    Year = year,
                    ISBN = isbn,
                    Pages = pagesOrIssueNumber
                };
            }
            else if (type == "Magazine")
            {
                item = new BorrowableMagazine
                {
                    Title = title,
                    Author = author,
                    Year = year,
                    ISBN = isbn,
                    IssueNumber = pagesOrIssueNumber
                };
            }

            if (item != null)
            {
                libraryItems.Add(item);
                RefreshBorrowedItems();
                BookTitleTB.Clear();
                TB1.Clear();
                TB2.Clear();
                TB3.Clear();
                PagesOrIssueTB.Clear();
                ItemTypeCB.SelectedIndex = -1;
            }
        }

        private void Borrow_Click(object sender, RoutedEventArgs e)
        {
            string isbn = iSBNTB.Text.Trim();
            if (string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("ISBN field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var item = libraryItems.FirstOrDefault(x => x.ISBN == isbn) as IBorrowable;
            if (item == null)
            {
                MessageBox.Show("No borrowable item found with that ISBN.", "Borrow Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (item.IsBorrowed)
            {
                MessageBox.Show("Item is already borrowed.", "Borrow Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            item.BorrowItem();
            RefreshBorrowedItems();
        }

        private void Return_Click(object sender, RoutedEventArgs e)
        {
            string isbn = iSBNTB.Text.Trim();
            if (string.IsNullOrEmpty(isbn))
            {
                MessageBox.Show("ISBN field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var item = libraryItems.FirstOrDefault(x => x.ISBN == isbn) as IBorrowable;
            if (item == null)
            {
                MessageBox.Show("No borrowable item found with that ISBN.", "Return Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!item.IsBorrowed)
            {
                MessageBox.Show("Item is not currently borrowed.", "Return Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            item.ReturnItem();
            RefreshBorrowedItems();
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string author = authorTB.Text.Trim();
            if (string.IsNullOrEmpty(author))
            {
                MessageBox.Show("Author field cannot be left blank.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var results = libraryItems
                .Where(item => item.Author.Equals(author, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            searchLB.ItemsSource = results;
        }

        private void RefreshBorrowedItems()
        {
            borrowReturnLB.ItemsSource = libraryItems.Where(x => x is IBorrowable b && b.IsBorrowed).ToList();
        }
    }
}