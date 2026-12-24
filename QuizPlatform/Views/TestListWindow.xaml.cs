using System.Collections.Generic;
using System.Windows;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public partial class TestListWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private readonly User _currentUser;

        public TestListWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadTests();
        }

        private void LoadTests()
        {
            List<Test> tests = _repository.GetAllTests();
            GridTests.ItemsSource = tests;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var teacherWindow = new TeacherWindow(_currentUser);
            teacherWindow.Show();
            this.Close();
        }
    }
}