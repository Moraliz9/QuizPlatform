using System.Windows;
using QuizPlatform.Models;

namespace QuizPlatform.Views
{
    public partial class TeacherWindow : Window
    {
        private User _currentUser;

        public TeacherWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            TxtWelcome.Text = "Добро пожаловать, " + user.Username + "!";
        }

        private void BtnCreateTest_Click(object sender, RoutedEventArgs e)
        {
            var window = new CreateTestWindow(_currentUser);
            window.Show();
        }

        private void BtnTestList_Click(object sender, RoutedEventArgs e)
        {
            var window = new TestListWindow(_currentUser);
            window.Show();
            this.Close();
        }

        private void BtnStats_Click(object sender, RoutedEventArgs e)
        {
            var window = new TestStatsWindow(_currentUser);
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