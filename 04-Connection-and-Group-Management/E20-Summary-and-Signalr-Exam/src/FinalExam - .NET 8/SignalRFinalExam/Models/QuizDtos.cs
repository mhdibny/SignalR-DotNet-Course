namespace SignalRFinalExam.Models
{
    public class QuizStartResponse
    {
        public Guid SessionId { get; set; }
        public int TotalQuestions { get; set; }
        public int CurrentQuestionNumber { get; set; }
        public QuizQuestionDto Question { get; set; } = new();
    }

    public class QuizQuestionDto
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public List<QuizOption> Options { get; set; } = [];
    }

    public class SubmitAnswerRequest
    {
        public Guid SessionId { get; set; }
        public int QuestionId { get; set; }
        public string SelectedOptionId { get; set; } = string.Empty;
    }

    public class AnswerFeedback
    {
        public bool IsCorrect { get; set; }
        public string Message { get; set; } = string.Empty;
        public string CorrectOptionId { get; set; } = string.Empty;
        public string CorrectOptionText { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public int CorrectAnswers { get; set; }
        public int AnsweredQuestions { get; set; }
        public bool HasNextQuestion { get; set; }
    }

    public class NextQuestionResponse
    {
        public bool IsCompleted { get; set; }
        public int CurrentQuestionNumber { get; set; }
        public int TotalQuestions { get; set; }
        public QuizQuestionDto? Question { get; set; }
    }

    public class ChallengeQuestion
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string Hint { get; set; } = string.Empty;
        public List<string> Topics { get; set; } = [];
    }
}
