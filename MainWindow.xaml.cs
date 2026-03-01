using System.Windows;
using WPF_Learn.Data;
using WPF_Learn.Repositories;
using WPF_Learn.Windows;

namespace WPF_Learn
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _dbContext;

        public MainWindow(AppDbContext dbContext)
        {
            InitializeComponent();

            _dbContext = dbContext;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow(_dbContext);
            loginWindow.Show();
            this.Close();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow(_dbContext);
            registerWindow.Show();
            this.Close();
        }
    }
}