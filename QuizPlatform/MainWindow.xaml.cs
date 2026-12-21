using System.Windows;
using QuizPlatform.Data;

namespace QuizPlatform
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DatabaseHelper.Initialize();
        }
    }
}