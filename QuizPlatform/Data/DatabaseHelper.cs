using System.Data.SQLite;

namespace QuizPlatform.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString =
            "Data Source=" + System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "QuizDatabase.db");

        public static void Initialize()
        {
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    CreateTables(connection);
                    SeedData(connection);
                }
                System.Windows.MessageBox.Show("База данных создана успешно.");
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show("Ошибка БД: " + ex.Message);
            }
        }

        private static void CreateTables(SQLiteConnection connection)
        {
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Tests (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    TimeLimitMinutes INTEGER NOT NULL,
                    CreatedByUserId INTEGER NOT NULL
                );
                cmd.CommandText = @
                CREATE TABLE IF NOT EXISTS Questions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TestId INTEGER,
                    Text TEXT,
                    QuestionType TEXT,
                    Score INTEGER DEFAULT 1,
                    FOREIGN KEY (TestId) REFERENCES Tests(Id)
                );
                CREATE TABLE IF NOT EXISTS Options (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    QuestionId INTEGER NOT NULL,
                    Text TEXT NOT NULL,
                    IsCorrect INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS Attempts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TestId INTEGER NOT NULL,
                    UserId INTEGER NOT NULL,
                    StartTime TEXT NOT NULL,
                    EndTime TEXT,
                    Score INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS AttemptAnswers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    AttemptId INTEGER NOT NULL,
                    QuestionId INTEGER NOT NULL,
                    SelectedOptionId INTEGER NOT NULL
                );";
            command.ExecuteNonQuery();
        }

        private static void SeedData(SQLiteConnection connection)
        {
            var check = connection.CreateCommand();
            check.CommandText = "SELECT COUNT(*) FROM Users;";
            long count = (long)check.ExecuteScalar();
            if (count > 0) return;

            AddUserIfNotExists(connection, "teacher", "123", "Teacher");
            AddUserIfNotExists(connection, "student", "123", "Student");

            var testCmd = connection.CreateCommand();
            testCmd.CommandText = "INSERT INTO Tests (Id, Title, Description, TimeLimitMinutes, CreatedByUserId) VALUES (1, 'Основы C#', 'Тест на знание базового синтаксиса', 10, 1);";
            testCmd.ExecuteNonQuery();

            var q1 = connection.CreateCommand();
            q1.CommandText = "INSERT INTO Questions (Id, TestId, Text, QuestionType) VALUES (1, 1, 'Какой тип данных используется для целых чисел в C#?', 'Single');";
            q1.ExecuteNonQuery();

            var q2 = connection.CreateCommand();
            q2.CommandText = "INSERT INTO Questions (Id, TestId, Text, QuestionType) VALUES (2, 1, 'Какое ключевое слово используется для создания объекта?', 'Single');";
            q2.ExecuteNonQuery();

            AddOptionIfNotExists(connection, 1, 1, "string", 0);
            AddOptionIfNotExists(connection, 2, 1, "int", 1);
            AddOptionIfNotExists(connection, 3, 1, "bool", 0);
            AddOptionIfNotExists(connection, 4, 2, "new", 1);
            AddOptionIfNotExists(connection, 5, 2, "create", 0);
            AddOptionIfNotExists(connection, 6, 2, "var", 0);
        }

        private static void AddUserIfNotExists(SQLiteConnection conn, string username, string password, string role)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT OR IGNORE INTO Users (Username, PasswordHash, Role) VALUES ('" + username + "', '" + password + "', '" + role + "');";
            cmd.ExecuteNonQuery();
        }

        private static void AddOptionIfNotExists(SQLiteConnection conn, int id, int questionId, string text, int isCorrect)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT OR IGNORE INTO Options (Id, QuestionId, Text, IsCorrect) VALUES (" + id + ", " + questionId + ", '" + text + "', " + isCorrect + ");";
            cmd.ExecuteNonQuery();
        }
    }
}