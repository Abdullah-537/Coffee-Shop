using CoffeeShop.Data;
using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class AttendancePage : Page
    {
        private CoffeeShopDbContext NewDb() => new();
        private bool _ready;

        public AttendancePage()
        {
            InitializeComponent();
            DpDate.SelectedDate = DateTime.Today;
            Loaded += async (s, e) => { await LoadAsync(); _ready = true; };
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            var date = DpDate.SelectedDate ?? DateTime.Today;
            TxtDate.Text = $"Showing attendance for {date:dddd, dd MMMM yyyy}";

            using var db = NewDb();
            // Ensure attendance records exist for all active employees
            var employees = await db.Employees.Where(e => e.IsActive).ToListAsync();
            foreach (var emp in employees)
            {
                bool exists = await db.Attendances.AnyAsync(
                    a => a.EmployeeID == emp.EmployeeID && a.Date.Date == date.Date);
                if (!exists)
                    db.Attendances.Add(new Attendance
                    {
                        EmployeeID = emp.EmployeeID,
                        Date = date.Date,
                        Status = "Absent"
                    });
            }
            await db.SaveChangesAsync();

            using var db2 = NewDb();
            var records = await db2.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date.Date == date.Date)
                .OrderBy(a => a.Employee!.FirstName)
                .ToListAsync();

            GridAtt.ItemsSource = records;
            TxtPresent.Text = records.Count(r => r.Status == "Present" || r.Status == "Late").ToString();
            TxtAbsent.Text  = records.Count(r => r.Status == "Absent").ToString();
            TxtOnShift.Text = records.Count(r => r.CheckIn != null && r.CheckOut == null).ToString();
            TxtTotal.Text   = records.Count.ToString();
        }

        private async void CheckIn_Click(object s, RoutedEventArgs e)
        {
            if (GridAtt.SelectedItem is not Attendance att) { MessageBox.Show("Select an employee."); return; }
            using var db = NewDb();
            var rec = await db.Attendances.FindAsync(att.AttendanceID);
            if (rec == null) return;
            rec.CheckIn = DateTime.Now;
            rec.Status  = DateTime.Now.TimeOfDay > new TimeSpan(9, 15, 0) ? "Late" : "Present";
            await db.SaveChangesAsync();
            await LoadAsync();
        }

        private async void CheckOut_Click(object s, RoutedEventArgs e)
        {
            if (GridAtt.SelectedItem is not Attendance att) { MessageBox.Show("Select an employee."); return; }
            if (att.CheckIn == null) { MessageBox.Show("Employee hasn't checked in yet."); return; }
            using var db = NewDb();
            var rec = await db.Attendances.FindAsync(att.AttendanceID);
            if (rec == null) return;
            rec.CheckOut     = DateTime.Now;
            rec.HoursWorked  = (decimal)(DateTime.Now - rec.CheckIn.Value).TotalHours;
            await db.SaveChangesAsync();
            await LoadAsync();
        }

        private async void Date_Changed(object s, SelectionChangedEventArgs e)
        { if (_ready) await LoadAsync(); }
    }
}
