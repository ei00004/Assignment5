using Assignment5;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Linq;


namespace Assignment5
{
    public partial class MainWindow : Window
    {
        private readonly DBContext _db = new();

        public ObservableCollection<Person> People { get; set; } = new();

        private string _searchText = "";

        public MainWindow()
        {
            InitializeComponent();

            _db.Database.EnsureCreated();

            People = new ObservableCollection<Person>(
                _db.People.ToList()
            );

            DataContext = this;

            SortByName_Click(this, new RoutedEventArgs());
        }

        private void RefreshPeople()
        {
            var results = People.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                results = results.Where(p =>
                    p.FirstName.Contains(_searchText,
                        StringComparison.OrdinalIgnoreCase) ||
                    p.LastName.Contains(_searchText,
                        StringComparison.OrdinalIgnoreCase));
            }

            PeopleGrid.ItemsSource = results.ToList();
        }

        private void Search_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            _searchText = SearchTextBox.Text;
            RefreshPeople();
        }

        private void AddPerson_Click(
            object sender, RoutedEventArgs e)
        {
            Person newPerson = new Person
            {
                FirstName = "New",
                LastName = "Person",
                Age = 18
            };

            People.Add(newPerson);

            RefreshPeople();

            PeopleGrid.SelectedItem = newPerson;
            PeopleGrid.ScrollIntoView(newPerson);

            FirstNameTextBox.Focus();
            FirstNameTextBox.SelectAll();
        }

        private void DeletePerson_Click(
            object sender, RoutedEventArgs e)
        {
            if (PeopleGrid.SelectedItem is Person selectedPerson)
            {
                People.Remove(selectedPerson);
                RefreshPeople();
            }
            else
            {
                MessageBox.Show("Select a person to delete.");
            }
        }

        private void Save_Click(
            object sender, RoutedEventArgs e)
        {
            _db.SaveChanges();

            MessageBox.Show("Changes saved successfully!");
        }

        private void SortByAge_Click(
            object sender, RoutedEventArgs e)
        {
            PeopleGrid.ItemsSource = People
                .OrderBy(p => p.Age)
                .ToList();
        }

        private void SortByName_Click(
            object sender, RoutedEventArgs e)
        {
            PeopleGrid.ItemsSource = People
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToList();
        }
    }
}
