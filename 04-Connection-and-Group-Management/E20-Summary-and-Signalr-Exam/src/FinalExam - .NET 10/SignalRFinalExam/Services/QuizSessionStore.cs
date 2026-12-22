using SignalRFinalExam.Models;
using System.Collections.Concurrent;

namespace SignalRFinalExam.Services
{
   
    public class QuizSessionStore
    {
        private readonly ConcurrentDictionary<Guid, QuizSession> _sessions = new();

        public QuizSession Create(string connectionId, List<int> questionOrder)
        {
            var session = new QuizSession
            {
                SessionId = Guid.NewGuid(),
                OwnerConnectionId = connectionId,
                QuestionOrder = questionOrder,
                StartedAt = DateTime.UtcNow
            };

            _sessions.TryAdd(session.SessionId, session);

            return session;
        }

        public bool TryGet(Guid sessionId, out QuizSession session)
        {
            return _sessions.TryGetValue(sessionId, out session!);
        }

        public void RemoveByConnectionId(string connectionId)
        {
            var sessions = _sessions
                .Where(x => x.Value.OwnerConnectionId == connectionId)
                .Select(x => x.Key)
                .ToList();

            foreach (var sessionId in sessions)
            {
                _sessions.TryRemove(sessionId, out _);
            }
        }
    }
}
