using CoffeeShop.Models;
using CoffeeShop.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class EmployeesPage : Page
    {
        private readonly EmployeeViewModel _vm;
        private Employee? _editing;

        public EmployeesPage()
        {
            InitializeComponent();
            _vm = new EmployeeViewModel();
            _ = LoadAsync();
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            await _vm.LoadAsync();
            GridEmployees.ItemsSource = _vm.Employees;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridEmployees.SelectedItem is Employee emp) PopulateForm(emp);
        }

        private void PopulateForm(Employee emp)
        {
            _editing           = emp;
            TxtFormTitle.Text  = "Edit Employee";
            TxtFirst.Text      = emp.FirstName;
            TxtLast.Text       = emp.LastName;
            TxtPhone.Text      = emp.Phone ?? "";
            TxtEmail.Text      = emp.Email ?? "";
            TxtSalary.Text     = emp.Salary.ToString("F2");
            TxtUsername.Text   = emp.Username ?? "";
            TxtPassword.Password = "";
            ChkActive.IsChecked = emp.IsActive;

            foreach (ComboBoxItem item in CmbRole.Items)
                if (item.Content.ToString() == emp.Role) { CmbRole.SelectedItem = item; break; }
        }

        private void AddNew_Click(object sender, RoutedEventArgs e)
        {
            _editing = new Employee();
            TxtFormTitle.Text = "New Employee";
            TxtFirst.Text = TxtLast.Text = TxtPhone.Text = TxtEmail.Text =
            TxtSalary.Text = TxtUsername.Text = "";
            TxtPassword.Password = "";
            ChkActive.IsChecked = true;
            CmbRole.SelectedIndex = 1;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null) { MessageBox.Show("Select or create an employee first."); return; }
            if (string.IsNullOrWhiteSpace(TxtFirst.Text))
            { MessageBox.Show("First name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            _editing.FirstName = TxtFirst.Text.Trim();
            _editing.LastName  = TxtLast.Text.Trim();
            _editing.Phone     = TxtPhone.Text.Trim();
            _editing.Email     = TxtEmail.Text.Trim();
            _editing.Role      = (CmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Barista";
            _editing.Username  = TxtUsername.Text.Trim();
            _editing.IsActive  = ChkActive.IsChecked == true;

            if (decimal.TryParse(TxtSalary.Text, out var sal)) _editing.Salary = sal;

            // Only update password if provided
            var pwd = TxtPassword.Password;
            if (!string.IsNullOrWhiteSpace(pwd))
                _editing.PasswordHash = pwd; // SaveAsync will hash it

            await _vm.SaveAsync(_editing);
            GridEmployees.ItemsSource = null;
            GridEmployees.ItemsSource = _vm.Employees;
            MessageBox.Show("Employee saved.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_editing == null || _editing.EmployeeID == 0) return;
            var r = MessageBox.Show($"Deactivate '{_editing.FullName}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            await _vm.DeleteAsync(_editing);
            GridEmployees.ItemsSource = null;
            GridEmployees.ItemsSource = _vm.Employees;
            _editing = null;
        }
    }
}
