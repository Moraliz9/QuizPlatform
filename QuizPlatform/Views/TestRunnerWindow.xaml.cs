using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public partial class TestRunnerWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private readonly User _currentUser;
        private readonly Test _test;
        private readonly List<Question> _questions;
        private readonly Dictionary<int, int> _selectedAnswers = new Dictionary<int, int>();
        private int _currentIndex = 0;
        private int _attemptId = 0;
        private int _remainingSeconds = 0;
        private DispatcherTimer _timer;

        public TestRunnerWindow(Test test, User user)
        {
            InitializeComponent();
            _test = test;
            _currentUser = user;
            _questions = _repository.GetQuestions(test.Id);
            TxtTestTitle.Text = test.Title;

            if (_questions.Count == 0)
            {
                MessageBox.Show("В тесте нет вопросов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Close();
                return;
            }

            _attemptId = _repository.StartAttempt(test.Id, user.Id);
            _remainingSeconds = test.TimeLimitMinutes * 60;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();

            ShowQuestion();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _remainingSeconds--;
            UpdateTimerText();
            if (_remainingSeconds <= 0)
            {
                _timer.Stop();
                MessageBox.Show("Время вышло!", "Тест завершён", MessageBoxButton.OK, MessageBoxImage.Warning);
                FinishTest();
            }
        }

        private void UpdateTimerText()
        {
            int minutes = _remainingSeconds / 60;
            int seconds = _remainingSeconds % 60;
            TxtTimer.Text = "Осталось: " + minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        private void ShowQuestion()
        {
            Question q = _questions[_currentIndex];
            TxtProgress.Text = "Вопрос " + (_currentIndex + 1) + " из " + _questions.Count;
            TxtQuestion.Text = q.Text;
            PanelOptions.Children.Clear();

            List<Option> options = _repository.GetOptions(q.Id);
            int selectedId;
            _selectedAnswers.TryGetValue(q.Id, out selectedId);

            foreach (Option opt in options)
            {
                RadioButton rb = new RadioButton();
                rb.Content = opt.Text;
                rb.Margin = new Thickness(0, 5, 0, 5);
                rb.Tag = opt.Id;
                rb.GroupName = "options";
                if (opt.Id == selectedId)
                {
                    rb.IsChecked = true;
                }
                PanelOptions.Children.Add(rb);
            }

            BtnBack.Visibility = _currentIndex == 0 ? Visibility.Collapsed : Visibility.Visible;
            BtnNext.Visibility = _currentIndex == _questions.Count - 1 ? Visibility.Collapsed : Visibility.Visible;
            BtnFinish.Visibility = _currentIndex == _questions.Count - 1 ? Visibility.Visible : Visibility.Collapsed;
        }

        private int GetSelectedOptionId()
        {
            foreach (UIElement child in PanelOptions.Children)
            {
                RadioButton rb = child as RadioButton;
                if (rb != null && rb.IsChecked == true)
                {
                    return (int)rb.Tag;
                }
            }
            return -1;
        }

        private void SaveCurrentAnswer()
        {
            int selected = GetSelectedOptionId();
            if (selected != -1)
            {
                _selectedAnswers[_questions[_currentIndex].Id] = selected;
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            if (_currentIndex > 0)
            {
                _currentIndex--;
                ShowQuestion();
            }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            if (_currentIndex < _questions.Count - 1)
            {
                _currentIndex++;
                ShowQuestion();
            }
        }

        private void BtnFinish_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            FinishTest();
        }

        private void FinishTest()
        {
            _timer.Stop();
            int score = 0;
            foreach (Question q in _questions)
            {
                int selected;
                if (_selectedAnswers.TryGetValue(q.Id, out selected))
                {
                    _repository.SaveAnswer(_attemptId, q.Id, selected);
                    if (_repository.IsAnswerCorrect(q.Id, selected))
                    {
                        score++;
                    }
                }
            }
            _repository.FinishAttempt(_attemptId, score);

            MessageBox.Show("Результат: " + score + " из " + _questions.Count,
                            "Тест завершён", MessageBoxButton.OK, MessageBoxImage.Information);

            var studentWindow = new StudentWindow(_currentUser);
            studentWindow.Show();
            this.Close();
        }
    }
}