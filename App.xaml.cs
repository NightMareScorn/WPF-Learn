using System.Windows;
using WPF_Learn.Data;
using WPF_Learn.Windows;
using Microsoft.EntityFrameworkCore;

namespace WPF_Learn
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly AppDbContext _dbContext = new AppDbContext();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            _dbContext.Database.Migrate();

            MainWindow window = new MainWindow(_dbContext);
            window.Show();
        }
    }

}
