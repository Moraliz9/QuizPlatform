using System;
using System.Collections.Generic;
using System.Data.SQLite;
using QuizPlatform.Models;

namespace QuizPlatform.Repositories
{
    public class Repository
    {
        private readonly string _connectionString =
            "Data Source=" + System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "QuizDatabase.db");

        public User Authenticate(string username, string password)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Username, PasswordHash, Role FROM Users WHERE Username = $u AND PasswordHash = $p";
                cmd.Parameters.AddWithValue("$u", username);
                cmd.Parameters.AddWithValue("$p", password);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new User
                        {
                            Id = r.GetInt32(0),
                            Username = r.GetString(1),
                            PasswordHash = r.GetString(2),
                            Role = r.GetString(3)
                        };
                    }
                }
            }
            return null;
        }

        public List<Test> GetAllTests()
        {
            var list = new List<Test>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Title, Description, TimeLimitMinutes, CreatedByUserId FROM Tests";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Test
                        {
                            Id = r.GetInt32(0),
                            Title = r.GetString(1),
                            Description = r.IsDBNull(2) ? "" : r.GetString(2),
                            TimeLimitMinutes = r.GetInt32(3),
                            CreatedByUserId = r.GetInt32(4)
                        });
                    }
                }
            }
            return list;
        }

        public List<Question> GetQuestions(int testId)
        {
            var list = new List<Question>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, TestId, Text, QuestionType, Score FROM Questions WHERE TestId = $tid";
                cmd.Parameters.AddWithValue("$tid", testId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Question
                        {
                            Id = r.GetInt32(0),
                            TestId = r.GetInt32(1),
                            Text = r.GetString(2),
                            QuestionType = r.GetString(3),
                            Score = r.GetInt32(4)
                        });
                    }
                }
            }
            return list;
        }

        public List<Option> GetOptions(int questionId)
        {
            var list = new List<Option>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, QuestionId, Text, IsCorrect FROM Options WHERE QuestionId = $qid";
                cmd.Parameters.AddWithValue("$qid", questionId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Option
                        {
                            Id = r.GetInt32(0),
                            QuestionId = r.GetInt32(1),
                            Text = r.GetString(2),
                            IsCorrect = r.GetInt32(3) == 1
                        });
                    }
                }
            }
            return list;
        }

        public int StartAttempt(int testId, int userId)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Attempts (TestId, UserId, StartTime, Score) VALUES ($t, $u, $s, 0); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$t", testId);
                cmd.Parameters.AddWithValue("$u", userId);
                cmd.Parameters.AddWithValue("$s", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void SaveAnswer(int attemptId, int questionId, int optionId)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO AttemptAnswers (AttemptId, QuestionId, SelectedOptionId) VALUES ($a, $q, $o)";
                cmd.Parameters.AddWithValue("$a", attemptId);
                cmd.Parameters.AddWithValue("$q", questionId);
                cmd.Parameters.AddWithValue("$o", optionId);
                cmd.ExecuteNonQuery();
            }
        }

        public void FinishAttempt(int attemptId, int score)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Attempts SET Score = $s, EndTime = $e WHERE Id = $id";
                cmd.Parameters.AddWithValue("$s", score);
                cmd.Parameters.AddWithValue("$e", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("$id", attemptId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Attempt> GetAttemptsByUser(int userId)
        {
            var list = new List<Attempt>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, TestId, UserId, StartTime, EndTime, Score FROM Attempts WHERE UserId = $u";
                cmd.Parameters.AddWithValue("$u", userId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Attempt
                        {
                            Id = r.GetInt32(0),
                            TestId = r.GetInt32(1),
                            UserId = r.GetInt32(2),
                            StartTime = DateTime.Parse(r.GetString(3)),
                            EndTime = r.IsDBNull(4) ? (DateTime?)null : DateTime.Parse(r.GetString(4)),
                            Score = r.GetInt32(5)
                        });
                    }
                }
            }
            return list;
        }

        public List<Attempt> GetAttemptsByTest(int testId)
        {
            var list = new List<Attempt>();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, TestId, UserId, StartTime, EndTime, Score FROM Attempts WHERE TestId = $t";
                cmd.Parameters.AddWithValue("$t", testId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Attempt
                        {
                            Id = r.GetInt32(0),
                            TestId = r.GetInt32(1),
                            UserId = r.GetInt32(2),
                            StartTime = DateTime.Parse(r.GetString(3)),
                            EndTime = r.IsDBNull(4) ? (DateTime?)null : DateTime.Parse(r.GetString(4)),
                            Score = r.GetInt32(5)
                        });
                    }
                }
            }
            return list;
        }

        public int CreateTest(string title, string description, int minutes, int userId)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Tests (Title, Description, TimeLimitMinutes, CreatedByUserId) VALUES ($t, $d, $m, $u); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$t", title);
                cmd.Parameters.AddWithValue("$d", description);
                cmd.Parameters.AddWithValue("$m", minutes);
                cmd.Parameters.AddWithValue("$u", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int CreateQuestion(int testId, string text, string questionType, int score = 1)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Questions (TestId, Text, QuestionType, Score) VALUES ($tid, $text, $type, $score); SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("$tid", testId);
                cmd.Parameters.AddWithValue("$text", text);
                cmd.Parameters.AddWithValue("$type", questionType);
                cmd.Parameters.AddWithValue("$score", score);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void CreateOption(int questionId, string text, bool isCorrect)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Options (QuestionId, Text, IsCorrect) VALUES ($q, $x, $c)";
                cmd.Parameters.AddWithValue("$q", questionId);
                cmd.Parameters.AddWithValue("$x", text);
                cmd.Parameters.AddWithValue("$c", isCorrect ? 1 : 0);
                cmd.ExecuteNonQuery();
            }
        }
        public Test GetTestById(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, Title, Description, TimeLimitMinutes, CreatedByUserId FROM Tests WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", id);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new Test
                        {
                            Id = r.GetInt32(0),
                            Title = r.GetString(1),
                            Description = r.IsDBNull(2) ? "" : r.GetString(2),
                            TimeLimitMinutes = r.GetInt32(3),
                            CreatedByUserId = r.GetInt32(4)
                        };
                    }
                }
            }
            return null;
        }

        public bool IsAnswerCorrect(int questionId, int selectedOptionId)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT IsCorrect FROM Options WHERE Id = $oid AND QuestionId = $qid";
                cmd.Parameters.AddWithValue("$oid", selectedOptionId);
                cmd.Parameters.AddWithValue("$qid", questionId);
                var result = cmd.ExecuteScalar();
                return result != null && Convert.ToInt32(result) == 1;
            }
        }
    }
}