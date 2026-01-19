using QuizBattle.Application.Interfaces;
using QuizBattle.Domain;

namespace QuizBattle.Application.Features.FinishSession
{
    public sealed class FinishQuizHandler
    {
        private readonly ISessionRepository _sessions;

        public FinishQuizHandler(ISessionRepository sessions)
        {
            _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
        }

        public async Task<FinishQuizResult> Handle(FinishQuizCommand cmd, CancellationToken ct = default)
        {
            if (cmd is null) throw new ArgumentNullException(nameof(cmd));
            if (cmd.SessionId == Guid.Empty) throw new ArgumentException("SessionId is required.", nameof(cmd.SessionId));

            var session = await _sessions.GetByIdAsync(cmd.SessionId, ct) ?? throw new DomainException($"Session '{cmd.SessionId}' hittades inte.");

            session.Finish(DateTime.UtcNow);

            await _sessions.UpdateAsync(session, ct);

            return new FinishQuizResult(session.Score, session.Answers.Count);
        }
    }
}