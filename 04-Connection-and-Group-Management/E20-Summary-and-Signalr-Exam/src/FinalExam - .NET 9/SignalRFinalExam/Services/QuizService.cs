using SignalRFinalExam.Models;
using System.Text.Json;

namespace SignalRFinalExam.Services
{
    public class QuizService
    {
        private readonly List<QuizQuestion> _questions;
        private readonly List<ChallengeQuestion> _challenges;

        public QuizService(IWebHostEnvironment environment)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var questionsPath = Path.Combine(
                environment.ContentRootPath,
                "Data",
                "questions.json"
            );

            var challengesPath = Path.Combine(
                environment.ContentRootPath,
                "Data",
                "challenges.json"
            );

            var questionsJson = File.ReadAllText(questionsPath);
            var challengesJson = File.ReadAllText(challengesPath);

            _questions = JsonSerializer.Deserialize<List<QuizQuestion>>(
                questionsJson,
                options
            ) ?? [];

            _challenges = JsonSerializer.Deserialize<List<ChallengeQuestion>>(
                challengesJson,
                options
            ) ?? [];

            if (_questions.Count != 30)
            {
                throw new InvalidOperationException("The quiz must contain exactly 30 questions.");
            }

            if (_questions.Select(x => x.Id).Distinct().Count() != _questions.Count)
            {
                throw new InvalidOperationException("Question IDs must be unique.");
            }
        }

        public List<int> GetRandomQuestionIds()
        {
            return _questions
                .OrderBy(_ => Random.Shared.Next())
                .Select(x => x.Id)
                .ToList();
        }

        public QuizQuestion? GetQuestion(int questionId)
        {
            return _questions.FirstOrDefault(x => x.Id == questionId);
        }

        public QuizQuestionDto CreateQuestionDto(QuizQuestion question)
        {
            return new QuizQuestionDto
            {
                Id = question.Id,
                Category = question.Category,
                Text = question.Text,
                Options = question.Options
            };
        }

        public QuizResult CreateResult(QuizSession session)
        {
            var completedAt = session.CompletedAt ?? DateTime.UtcNow;

            var review = session.QuestionOrder.Select(questionId =>
            {
                var question = GetQuestion(questionId)!;
                var answer = session.Answers.First(x => x.QuestionId == questionId);

                var selectedOption = question.Options.First(
                    x => x.Id == answer.SelectedOptionId
                );

                var correctOption = question.Options.First(
                    x => x.Id == question.CorrectOptionId
                );

                return new QuizReviewItem
                {
                    QuestionId = question.Id,
                    QuestionText = question.Text,
                    SelectedOptionId = answer.SelectedOptionId,
                    SelectedOptionText = selectedOption.Text,
                    CorrectOptionId = question.CorrectOptionId,
                    CorrectOptionText = correctOption.Text,
                    IsCorrect = answer.IsCorrect,
                    Explanation = question.Explanation
                };
            }).ToList();

            var correctAnswers = session.Answers.Count(x => x.IsCorrect);
            var wrongAnswers = session.Answers.Count - correctAnswers;

            return new QuizResult
            {
                TotalQuestions = session.QuestionOrder.Count,
                CorrectAnswers = correctAnswers,
                WrongAnswers = wrongAnswers,
                Percentage = Math.Round(
                    correctAnswers * 100.0 / session.QuestionOrder.Count,
                    2
                ),
                DurationInSeconds = Math.Round(
                    (completedAt - session.StartedAt).TotalSeconds,
                    2
                ),
                Review = review
            };
        }

        public List<ChallengeQuestion> GetChallenges()
        {
            return _challenges;
        }
    }
}
