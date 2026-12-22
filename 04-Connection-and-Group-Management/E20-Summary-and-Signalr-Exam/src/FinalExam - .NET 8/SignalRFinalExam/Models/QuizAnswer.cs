namespace SignalRFinalExam.Models
{
    public class QuizAnswer
    {
        public int QuestionId { get; set; }
        public string SelectedOptionId { get; set; } = string.Empty;
        public string CorrectOptionId { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; }
    }
}
