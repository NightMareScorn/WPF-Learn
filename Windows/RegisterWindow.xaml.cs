using System.Windows;
using WPF_Learn.Data;
using WPF_Learn.Models;
using WPF_Learn.Repositories;

namespace WPF_Learn.Windows
{
    /// <summary>
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private readonly UserRepository _userRepository;
        private readonly AppDbContext _dbContext;

        public RegisterWindow(AppDbContext dbContext)
        {
            InitializeComponent();

            _dbContext = dbContext;
            _userRepository = new UserRepository(_dbContext);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text;
            string firstName = FirstNameTextBox.Text;
            string lastName = LastNameTextBox.Text;
            string password = PasswordTextBox.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi!", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var existingUser = _userRepository.FindUserByEmail(email);
            if (existingUser != null)
            {
                MessageBox.Show("Email này đã được đăng ký. Vui lòng dùng email khác!", "Lỗi!", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            User newUser = new User
            {
                Email = email,
                Password = password,
                FirstName = firstName,
                LastName = lastName
            };
            _userRepository.AddNewUser(newUser);

            HomeWindow homeWindow = new HomeWindow(newUser);
            homeWindow.Show();
            this.Close();
        }
    }
}
