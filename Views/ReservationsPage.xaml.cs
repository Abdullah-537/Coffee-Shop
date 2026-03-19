using CoffeeShop.Data;
using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShop.Views
{
    public partial class ReservationsPage : Page
    {
        private CoffeeShopDbContext NewDb() => new();
        private Reservation? _editing;
        private bool _ready;

        public ReservationsPage()
        {
            InitializeComponent();
            DpFilter.SelectedDate = DateTime.Today;
            PopulateTimeSlots();
            Loaded += async (s, e) => { await LoadAsync(); _ready = true; };
        }

        private void PopulateTimeSlots()
        {
            for (int h = 7; h <= 22; h++)
                foreach (int m in new[] { 0, 30 })
                    CmbTime.Items.Add(new TimeSpan(h, m, 0).ToString(@"hh\:mm"));
            CmbTime.SelectedIndex = 6;
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            using var db = NewDb();
            var query = db.Reservations
                .Include(r => r.Table)
                .Include(r => r.Customer)
                .OrderBy(r => r.ReservationDate).ThenBy(r => r.ReservationTime);

            var date = DpFilter.SelectedDate;
            var list = date.HasValue
                ? await query.Where(r => r.ReservationDate.Date == date.Value.Date).ToListAsync()
                : await query.ToListAsync();

            GridRes.ItemsSource = list;
            TxtCount.Text = $"{list.Count} reservation{(list.Count == 1 ? "" : "s")}";

            using var db2 = NewDb();
            CmbTable.ItemsSource = await db2.ShopTables.OrderBy(t => t.TableNumber).ToListAsync();
            CmbTable.DisplayMemberPath = "TableNumber";
        }

        private void Grid_SelectionChanged(object s, SelectionChangedEventArgs e)
        {
            if (GridRes.SelectedItem is Reservation r) PopulateForm(r);
        }

        private void PopulateForm(Reservation r)
        {
            _editing = r;
            TxtFormTitle.Text  = $"Editing — {r.GuestName}";
            TxtName.Text       = r.GuestName;
            TxtPhone.Text      = r.GuestPhone ?? "";
            DpDate.SelectedDate= r.ReservationDate;
            TxtGuests.Text     = r.GuestCount.ToString();
            TxtDuration.Text   = r.DurationMinutes.ToString();
            TxtRequests.Text   = r.SpecialRequests ?? "";
            CmbTime.Text       = r.ReservationTime.ToString(@"hh\:mm");
            foreach (ComboBoxItem item in CmbStatus.Items)
                if (item.Content.ToString() == r.Status) { CmbStatus.SelectedItem = item; break; }
            foreach (var t in CmbTable.Items)
                if (t is ShopTable st && st.TableID == r.TableID) { CmbTable.SelectedItem = st; break; }
        }

        private void AddNew_Click(object s, RoutedEventArgs e)
        {
            _editing = null;
            TxtFormTitle.Text = "New Reservation";
            TxtName.Text = TxtPhone.Text = TxtRequests.Text = "";
            TxtGuests.Text = "2"; TxtDuration.Text = "90";
            DpDate.SelectedDate = DateTime.Today;
            CmbStatus.SelectedIndex = 0;
        }

        private async void Save_Click(object s, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            { MessageBox.Show("Guest name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            if (!DpDate.SelectedDate.HasValue)
            { MessageBox.Show("Please select a date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

            var res = _editing ?? new Reservation();
            res.GuestName        = TxtName.Text.Trim();
            res.GuestPhone       = TxtPhone.Text.Trim();
            res.ReservationDate  = DpDate.SelectedDate!.Value;
            res.SpecialRequests  = TxtRequests.Text.Trim();
            res.Status           = (CmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Confirmed";
            if (int.TryParse(TxtGuests.Text, out int g))   res.GuestCount       = g;
            if (int.TryParse(TxtDuration.Text, out int d)) res.DurationMinutes  = d;
            if (TimeSpan.TryParse(CmbTime.Text, out var t)) res.ReservationTime = t;
            if (CmbTable.SelectedItem is ShopTable st)      res.TableID         = st.TableID;

            using var db = NewDb();
            if (res.ReservationID == 0) db.Reservations.Add(res);
            else db.Reservations.Update(res);
            await db.SaveChangesAsync();

            await LoadAsync();
            MessageBox.Show("✅ Reservation saved.", "Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void Delete_Click(object s, RoutedEventArgs e)
        {
            if (_editing == null || _editing.ReservationID == 0) return;
            if (MessageBox.Show($"Delete reservation for '{_editing.GuestName}'?", "Confirm",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            using var db = NewDb();
            db.Reservations.Remove(_editing);
            await db.SaveChangesAsync();
            _editing = null; await LoadAsync();
        }

        private async void DateFilter_Changed(object s, SelectionChangedEventArgs e)
        { if (_ready) await LoadAsync(); }
        private async void Today_Click(object s, RoutedEventArgs e)
        { DpFilter.SelectedDate = DateTime.Today; await LoadAsync(); }
        private async void All_Click(object s, RoutedEventArgs e)
        { DpFilter.SelectedDate = null; await LoadAsync(); }
    }
}
