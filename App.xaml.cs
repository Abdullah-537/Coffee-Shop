using CoffeeShop.Data;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace CoffeeShop
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Drop and recreate on schema change — use Migrate() in production
            using var db = new CoffeeShopDbContext();
            await db.Database.MigrateAsync();
        }
    }
}
