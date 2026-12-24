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

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.Filter = "CSV (Excel)|*.csv";
            dialog.FileName = "my_results.csv";
            if (dialog.ShowDialog() == true)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("Тест;Начало;Балл");
                foreach (var row in (List<MyResultRow>)GridAttempts.ItemsSource)
                {
                    sb.AppendLine(row.TestTitle + ";" + row.StartTime.ToString("dd.MM.yyyy HH:mm") + ";" + row.Score);
                }
                System.IO.File.WriteAllText(dialog.FileName, sb.ToString(), System.Text.Encoding.UTF8);
                MessageBox.Show("Файл сохранён. Откройте его в Excel.", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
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