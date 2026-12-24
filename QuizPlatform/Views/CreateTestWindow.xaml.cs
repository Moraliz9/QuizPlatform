using System.Windows;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public partial class CreateTestWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private readonly User _currentUser;
        private int _currentTestId;

        public CreateTestWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void BtnCreateTest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitle.Text))
            {
                MessageBox.Show("Введите название теста", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int minutes;
            if (!int.TryParse(TxtTime.Text, out minutes) || minutes < 1)
            {
                MessageBox.Show("Введите корректное время в минутах", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentTestId = _repository.CreateTest(TxtTitle.Text, TxtDescription.Text, minutes, _currentUser.Id);
            TxtStatus.Text = "Тест создан. Теперь добавьте вопросы.";
            PanelQuestion.Visibility = Visibility.Visible;
        }

        private void BtnAddQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTestId == 0)
            {
                MessageBox.Show("Сначала создайте тест", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtQuestion.Text))
            {
                MessageBox.Show("Введите текст вопроса", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int score = 1;
            if (TxtScore != null && !int.TryParse(TxtScore.Text, out score) || score < 1)
            {
                MessageBox.Show("Введите корректное количество баллов (минимум 1)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtOpt1.Text) || string.IsNullOrWhiteSpace(TxtOpt2.Text))
            {
                MessageBox.Show("Заполните хотя бы два варианта ответа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!(Chk1.IsChecked == true || Chk2.IsChecked == true || Chk3.IsChecked == true || Chk4.IsChecked == true))
            {
                MessageBox.Show("Отметьте хотя бы один правильный ответ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string questionType = "Single";
            if (CmbQuestionType != null && CmbQuestionType.SelectedIndex == 1)
            {
                questionType = "Multiple";
            }
            else if (CmbQuestionType != null && CmbQuestionType.SelectedIndex == 2)
            {
                questionType = "Open";
            }

            int questionId = _repository.CreateQuestion(_currentTestId, TxtQuestion.Text, questionType, score);

            if (!string.IsNullOrWhiteSpace(TxtOpt1.Text))
                _repository.CreateOption(questionId, TxtOpt1.Text, Chk1.IsChecked == true);
            if (!string.IsNullOrWhiteSpace(TxtOpt2.Text))
                _repository.CreateOption(questionId, TxtOpt2.Text, Chk2.IsChecked == true);
            if (!string.IsNullOrWhiteSpace(TxtOpt3.Text))
                _repository.CreateOption(questionId, TxtOpt3.Text, Chk3.IsChecked == true);
            if (!string.IsNullOrWhiteSpace(TxtOpt4.Text))
                _repository.CreateOption(questionId, TxtOpt4.Text, Chk4.IsChecked == true);

            TxtQuestion.Text = "";
            TxtOpt1.Text = "";
            TxtOpt2.Text = "";
            TxtOpt3.Text = "";
            TxtOpt4.Text = "";
            Chk1.IsChecked = false;
            Chk2.IsChecked = false;
            Chk3.IsChecked = false;
            Chk4.IsChecked = false;
            if (TxtScore != null) TxtScore.Text = "1";

            MessageBox.Show("Вопрос добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}