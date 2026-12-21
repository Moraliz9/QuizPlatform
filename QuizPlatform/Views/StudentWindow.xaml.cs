using System.Windows;
using QuizPlatform.Models;

namespace QuizPlatform.Views
{
    public partial class StudentWindow : Window
    {
        private User _currentUser;

        public StudentWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            TxtWelcome.Text = "Добро пожаловать, " + user.Username + "!";
        }

        private void BtnTakeTest_Click(object sender, RoutedEventArgs e)
        {
            var window = new TakeTestWindow(_currentUser);
            window.Show();
            this.Close();
        }

        private void BtnResults_Click(object sender, RoutedEventArgs e)
        {
            var window = new MyResultsWindow(_currentUser);
            window.Show();
            this.Close();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}