using System.Collections.Generic;
using System.Windows;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public partial class TakeTestWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private readonly User _currentUser;

        public TakeTestWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadTests();
        }

        private void LoadTests()
        {
            List<Test> tests = _repository.GetAllTests();
            LstTests.ItemsSource = tests;
            if (tests.Count > 0)
            {
                LstTests.SelectedIndex = 0;
            }
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            var selected = LstTests.SelectedItem as Test;
            if (selected == null)
            {
                MessageBox.Show("Выберите тест из списка", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var runner = new TestRunnerWindow(selected, _currentUser);
            runner.Show();
            this.Close();
        }
    }
}