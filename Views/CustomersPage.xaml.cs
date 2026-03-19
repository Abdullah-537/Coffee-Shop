using CoffeeShop.Models;
using CoffeeShop.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class CustomersPage : Page
    {
        private readonly CustomerViewModel _vm;
        private Customer? _editing;

        public CustomersPage()
        {
            InitializeComponent();
            _vm = new CustomerViewModel();
            _ = LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            await _vm.LoadAsync();
            Grid1.ItemsSource = _vm.Customers;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Grid1.SelectedItem is Customer c) PopulateForm(c);
        }

        private void PopulateForm(Customer c)
        {
            _editing       = c;
            TxtTitle.Text  = "Edit Customer";
            TxtFirst.Text  = c.FirstName;
            TxtLast.Text   = c.LastName ?? "";
            TxtPhone.Text  = c.Phone ?? "";
            TxtEmail.Text  = c.Email ?? "";
            TxtNotes.Text  = c.Notes ?? "";
        }

        private void AddNew_Click(object sender, RoutedEventArgs e)
        {
            _editing = new Customer();
            TxtTitle.Text = "New Customer";
            TxtFirst.Text = TxtLast.Text = TxtPhone.Text = TxtEmail.Text = TxtNotes.Text = "";
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null) { MessageBox.Show("Select or create a customer first."); return; }
            if (string.IsNullOrWhiteSpace(TxtFirst.Text))
            { MessageBox.Show("First name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            _editing.FirstName = TxtFirst.Text.Trim();
            _editing.LastName  = TxtLast.Text.Trim();
            _editing.Phone     = TxtPhone.Text.Trim();
            _editing.Email     = TxtEmail.Text.Trim();
            _editing.Notes     = TxtNotes.Text.Trim();

            await _vm.SaveAsync(_editing);
            Grid1.ItemsSource = null;
            Grid1.ItemsSource = _vm.Customers;
            MessageBox.Show("Customer saved.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null || _editing.CustomerID == 0) return;
            var r = MessageBox.Show($"Delete '{_editing.FullName}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            await _vm.DeleteAsync(_editing);
            Grid1.ItemsSource = null;
            Grid1.ItemsSource = _vm.Customers;
            _editing = null;
        }
    }
}
