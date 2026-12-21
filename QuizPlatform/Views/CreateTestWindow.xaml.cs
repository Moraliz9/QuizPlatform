using System.Windows;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public partial class CreateTestWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private int _userId;
        private int _currentTestId = 0;

        public CreateTestWindow(User user)
        {
            InitializeComponent();
            _userId = user.Id;
        }

        private void BtnCreateTest_Click(object sender, RoutedEventArgs e)
        {
            string title = TxtTitle.Text.Trim();
            string description = TxtDescription.Text.Trim();
            int minutes;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название теста", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(TxtTime.Text.Trim(), out minutes) || minutes <= 0)
            {
                MessageBox.Show("Введите корректное время в минутах", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentTestId = _repository.CreateTest(title, description, minutes, _userId);
            TxtStatus.Text = "Тест создан (ID = " + _currentTestId + "). Теперь добавляйте вопросы.";
            PanelQuestion.Visibility = Visibility.Visible;
        }

        private void BtnAddQuestion_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTestId == 0)
            {
                MessageBox.Show("Сначала создайте тест", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string text = TxtQuestion.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Введите текст вопроса", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string[] options = { TxtOpt1.Text.Trim(), TxtOpt2.Text.Trim(), TxtOpt3.Text.Trim(), TxtOpt4.Text.Trim() };
            bool[] correct = { Chk1.IsChecked == true, Chk2.IsChecked == true, Chk3.IsChecked == true, Chk4.IsChecked == true };

            int filled = 0;
            for (int i = 0; i < options.Length; i++)
            {
                if (!string.IsNullOrEmpty(options[i])) filled++;
            }
            if (filled < 2)
            {
                MessageBox.Show("Заполните минимум 2 варианта ответа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int correctCount = 0;
            for (int i = 0; i < correct.Length; i++)
            {
                if (correct[i]) correctCount++;
            }
            if (correctCount == 0)
            {
                MessageBox.Show("Отметьте хотя бы один правильный ответ", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string type = correctCount == 1 ? "Single" : "Multiple";
            int questionId = _repository.CreateQuestion(_currentTestId, text, type);

            for (int i = 0; i < options.Length; i++)
            {
                if (!string.IsNullOrEmpty(options[i]))
                {
                    _repository.CreateOption(questionId, options[i], correct[i]);
                }
            }

            TxtQuestion.Clear();
            TxtOpt1.Clear(); TxtOpt2.Clear(); TxtOpt3.Clear(); TxtOpt4.Clear();
            Chk1.IsChecked = false; Chk2.IsChecked = false; Chk3.IsChecked = false; Chk4.IsChecked = false;

            MessageBox.Show("Вопрос добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}