using System.Windows;
using QuizPlatform.Views;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public partial class LoginWindow : Window
    {
        private readonly Repository _repository = new Repository();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = TxtUsername.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            var user = _repository.Authenticate(username, password);

            if (user == null)
            {
                ShowError("Неверный логин или пароль");
                return;
            }

            TxtError.Visibility = Visibility.Collapsed;

            if (user.Role == "Teacher")
            {
                var teacherWindow = new TeacherWindow(user);
                teacherWindow.Show();
            }
            else
            {
                var studentWindow = new StudentWindow(user);
                studentWindow.Show();
            }

            this.Close();
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}