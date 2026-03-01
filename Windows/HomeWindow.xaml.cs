using System.Windows;
using WPF_Learn.Data;
using WPF_Learn.Models;

namespace WPF_Learn.Windows
{
    /// <summary>
    /// Interaction logic for HomeWindow.xaml
    /// </summary>
    public partial class HomeWindow : Window
    {
        public HomeWindow()
        {
            InitializeComponent();
        }

        public HomeWindow(User currentUser)
        {
            InitializeComponent();
            if (currentUser != null)
            {
                MainTextBox.Text = $"Welcome back, {currentUser.FirstName} {currentUser.LastName}";
            }
        }
    }
}
