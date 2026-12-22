namespace SignalRFinalExam.Models
{
    public class QuizSession
    {
        public Guid SessionId { get; set; }
        public string OwnerConnectionId { get; set; } = string.Empty;
        public List<int> QuestionOrder { get; set; } = [];
        public List<QuizAnswer> Answers { get; set; } = [];
        public int CurrentQuestionIndex { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsWaitingForNextQuestion { get; set; }
    }
}
