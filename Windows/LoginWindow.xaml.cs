using System.Windows;
using WPF_Learn.Data;
using WPF_Learn.Repositories;

namespace WPF_Learn.Windows
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UserRepository _userRepository;
        private readonly AppDbContext _dbContext;

        public LoginWindow(AppDbContext dbContext)
        {
            InitializeComponent();

            _dbContext = dbContext;
            _userRepository = new UserRepository(_dbContext);
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text;
            string password = PasswordTextBox.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và Mật khẩu!", "Lỗi!", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isValidUser = _userRepository.Exists(email, password);
            if(isValidUser)
            {
                var loggedInUser = _userRepository.FindUserByEmail(email);
                HomeWindow homeWindow = new HomeWindow(loggedInUser);
                homeWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Nhập sai mật khẩu! Vui lòng thử lại.", "Lỗi!", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
