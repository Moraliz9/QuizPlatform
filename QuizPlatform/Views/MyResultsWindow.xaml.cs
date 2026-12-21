using System.Collections.Generic;
using System.Linq;
using System.Windows;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public class MyResultRow
    {
        public string TestTitle { get; set; }
        public System.DateTime StartTime { get; set; }
        public int Score { get; set; }
    }

    public partial class MyResultsWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private readonly User _currentUser;

        public MyResultsWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadResults();
        }

        private void LoadResults()
        {
            List<Attempt> attempts = _repository.GetAttemptsByUser(_currentUser.Id);
            List<Test> allTests = _repository.GetAllTests();
            List<MyResultRow> rows = new List<MyResultRow>();

            foreach (Attempt a in attempts)
            {
                Test t = allTests.FirstOrDefault(x => x.Id == a.TestId);
                rows.Add(new MyResultRow
                {
                    TestTitle = t != null ? t.Title : "Тест #" + a.TestId,
                    StartTime = a.StartTime,
                    Score = a.Score
                });
            }

            GridAttempts.ItemsSource = rows;

            if (rows.Count > 0)
            {
                double avg = rows.Average(r => (double)r.Score);
                TxtSummary.Text = "Всего попыток: " + rows.Count + "   |   Средний балл: " + avg.ToString("0.0");
            }
            else
            {
                TxtSummary.Text = "Попыток пока нет.";
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var studentWindow = new StudentWindow(_currentUser);
            studentWindow.Show();
            this.Close();
        }
    }
}