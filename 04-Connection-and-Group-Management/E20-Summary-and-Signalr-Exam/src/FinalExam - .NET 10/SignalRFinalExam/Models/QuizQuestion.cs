namespace SignalRFinalExam.Models
{
    public class QuizQuestion
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public List<QuizOption> Options { get; set; } = [];
        public string CorrectOptionId { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
    }
}
