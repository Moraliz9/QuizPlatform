namespace QuizPlatform.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string Text { get; set; }
        public string QuestionType { get; set; }
        public int Score { get; set; }
    }
}