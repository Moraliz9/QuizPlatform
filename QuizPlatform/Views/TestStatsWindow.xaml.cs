using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuizPlatform.Models;
using QuizPlatform.Repositories;

namespace QuizPlatform.Views
{
    public class TestStatRow
    {
        public string Username { get; set; }
        public System.DateTime StartTime { get; set; }
        public int Score { get; set; }
    }

    public partial class TestStatsWindow : Window
    {
        private readonly Repository _repository = new Repository();
        private readonly User _currentUser;
        private List<Test> _tests;

        public TestStatsWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _tests = _repository.GetAllTests();
            CmbTests.ItemsSource = _tests;
            CmbTests.DisplayMemberPath = "Title";
            if (_tests.Count > 0)
            {
                CmbTests.SelectedIndex = 0;
            }
        }

        private void CmbTests_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = CmbTests.SelectedItem as Test;
            if (selected == null) return;

            List<Attempt> attempts = _repository.GetAttemptsByTest(selected.Id);
            List<TestStatRow> rows = new List<TestStatRow>();

            foreach (Attempt a in attempts)
            {
                rows.Add(new TestStatRow
                {
                    Username = "Студент #" + a.UserId,
                    StartTime = a.StartTime,
                    Score = a.Score
                });
            }

            GridAttempts.ItemsSource = rows;

            if (rows.Count > 0)
            {
                double avg = rows.Average(r => (double)r.Score);
                int max = rows.Max(r => r.Score);
                int min = rows.Min(r => r.Score);
                TxtSummary.Text = "Попыток: " + rows.Count + "   |   Средний балл: " + avg.ToString("0.0") + "   |   Макс: " + max + "   |   Мин: " + min;
            }
            else
            {
                TxtSummary.Text = "Попыток по этому тесту ещё нет.";
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            var teacherWindow = new TeacherWindow(_currentUser);
            teacherWindow.Show();
            this.Close();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog();
            dialog.Filter = "CSV (Excel)|*.csv";
            dialog.FileName = "test_stats.csv";
            if (dialog.ShowDialog() == true)
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("Студент;Начало;Балл");
                foreach (var row in (List<TestStatRow>)GridAttempts.ItemsSource)
                {
                    sb.AppendLine(row.Username + ";" + row.StartTime.ToString("dd.MM.yyyy HH:mm") + ";" + row.Score);
                }
                System.IO.File.WriteAllText(dialog.FileName, sb.ToString(), System.Text.Encoding.UTF8);
                MessageBox.Show("Файл сохранён. Откройте его в Excel.", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}