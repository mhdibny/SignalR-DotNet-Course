using Microsoft.AspNetCore.SignalR;
using SignalRFinalExam.Models;
using SignalRFinalExam.Services;

namespace SignalRFinalExam.Hubs
{
    public class QuizHub : Hub
    {
        private readonly QuizService _quizService;
        private readonly QuizSessionStore _sessionStore;

        public QuizHub(
            QuizService quizService,
            QuizSessionStore sessionStore)
        {
            _quizService = quizService;
            _sessionStore = sessionStore;
        }

        public QuizStartResponse StartQuiz()
        {
            var questionOrder = _quizService.GetRandomQuestionIds();

            var session = _sessionStore.Create(
                Context.ConnectionId,
                questionOrder
            );

            var firstQuestion = _quizService.GetQuestion(
                session.QuestionOrder[0]
            )!;

            return new QuizStartResponse
            {
                SessionId = session.SessionId,
                TotalQuestions = session.QuestionOrder.Count,
                CurrentQuestionNumber = 1,
                Question = _quizService.CreateQuestionDto(firstQuestion)
            };
        }

        public AnswerFeedback SubmitAnswer(SubmitAnswerRequest request)
        {
            if (!_sessionStore.TryGet(request.SessionId, out var session))
            {
                throw new HubException("آزمون موردنظر پیدا نشد.");
            }

            lock (session)
            {
                ValidateSession(session);

                if (session.IsCompleted || session.IsWaitingForNextQuestion)
                {
                    throw new HubException("پاسخ این سؤال قبلاً ثبت شده است.");
                }

                var expectedQuestionId = session.QuestionOrder[
                    session.CurrentQuestionIndex
                ];

                if (request.QuestionId != expectedQuestionId)
                {
                    throw new HubException("شناسه سؤال معتبر نیست.");
                }

                var question = _quizService.GetQuestion(request.QuestionId);

                if (question is null)
                {
                    throw new HubException("سؤال موردنظر پیدا نشد.");
                }

                var selectedOption = question.Options.FirstOrDefault(
                    x => x.Id == request.SelectedOptionId
                );

                if (selectedOption is null)
                {
                    throw new HubException("گزینه انتخاب‌شده معتبر نیست.");
                }

                var isCorrect = selectedOption.Id == question.CorrectOptionId;

                var answer = new QuizAnswer
                {
                    QuestionId = question.Id,
                    SelectedOptionId = selectedOption.Id,
                    CorrectOptionId = question.CorrectOptionId,
                    IsCorrect = isCorrect,
                    AnsweredAt = DateTime.UtcNow
                };

                session.Answers.Add(answer);
                session.IsWaitingForNextQuestion = true;

                var correctOption = question.Options.First(
                    x => x.Id == question.CorrectOptionId
                );

                return new AnswerFeedback
                {
                    IsCorrect = isCorrect,
                    Message = isCorrect
                        ? "آفرین! پاسخ شما درست بود."
                        : "پاسخ شما اشتباه بود. پاسخ صحیح را بررسی کنید.",
                    CorrectOptionId = correctOption.Id,
                    CorrectOptionText = correctOption.Text,
                    Explanation = question.Explanation,
                    CorrectAnswers = session.Answers.Count(x => x.IsCorrect),
                    AnsweredQuestions = session.Answers.Count,
                    HasNextQuestion = session.CurrentQuestionIndex <
                        session.QuestionOrder.Count - 1
                };
            }
        }

        public NextQuestionResponse NextQuestion(Guid sessionId)
        {
            if (!_sessionStore.TryGet(sessionId, out var session))
            {
                throw new HubException("آزمون موردنظر پیدا نشد.");
            }

            lock (session)
            {
                ValidateSession(session);

                if (session.IsCompleted || !session.IsWaitingForNextQuestion)
                {
                    throw new HubException("ابتدا باید به سؤال فعلی پاسخ دهید.");
                }

                if (session.CurrentQuestionIndex >= session.QuestionOrder.Count - 1)
                {
                    return new NextQuestionResponse
                    {
                        IsCompleted = true,
                        TotalQuestions = session.QuestionOrder.Count,
                        CurrentQuestionNumber = session.QuestionOrder.Count
                    };
                }

                session.CurrentQuestionIndex++;
                session.IsWaitingForNextQuestion = false;

                var question = _quizService.GetQuestion(
                    session.QuestionOrder[session.CurrentQuestionIndex]
                )!;

                return new NextQuestionResponse
                {
                    IsCompleted = false,
                    CurrentQuestionNumber = session.CurrentQuestionIndex + 1,
                    TotalQuestions = session.QuestionOrder.Count,
                    Question = _quizService.CreateQuestionDto(question)
                };
            }
        }

        public QuizResult FinishQuiz(Guid sessionId)
        {
            if (!_sessionStore.TryGet(sessionId, out var session))
            {
                throw new HubException("آزمون موردنظر پیدا نشد.");
            }

            lock (session)
            {
                ValidateSession(session);

                if (session.IsCompleted)
                {
                    return _quizService.CreateResult(session);
                }

                if (session.Answers.Count != session.QuestionOrder.Count)
                {
                    throw new HubException("هنوز تمام سؤال‌ها پاسخ داده نشده‌اند.");
                }

                session.IsCompleted = true;
                session.CompletedAt = DateTime.UtcNow;

                return _quizService.CreateResult(session);
            }
        }

        public List<ChallengeQuestion> GetChallenges(Guid sessionId)
        {
            if (!_sessionStore.TryGet(sessionId, out var session))
            {
                throw new HubException("آزمون موردنظر پیدا نشد.");
            }

            lock (session)
            {
                ValidateSession(session);

                if (!session.IsCompleted)
                {
                    throw new HubException("ابتدا باید آزمون را به پایان برسانید.");
                }

                return _quizService.GetChallenges();
            }
        }

        private void ValidateSession(QuizSession session)
        {
            if (session.OwnerConnectionId != Context.ConnectionId)
            {
                throw new HubException("شما اجازه دسترسی به این آزمون را ندارید.");
            }
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _sessionStore.RemoveByConnectionId(Context.ConnectionId);

            return base.OnDisconnectedAsync(exception);
        }
    }
}
