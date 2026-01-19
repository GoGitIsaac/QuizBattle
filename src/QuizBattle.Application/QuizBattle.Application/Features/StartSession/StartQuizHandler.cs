using QuizBattle.Application.Interfaces;
using QuizBattle.Domain;

namespace QuizBattle.Application.Features.StartSession
{
    public sealed class StartQuizHandler
    {
        private readonly IQuestionRepository _questions;
        private readonly ISessionRepository _sessions;

        public StartQuizHandler(IQuestionRepository questions, ISessionRepository sessions)
        {
            _questions = questions ?? throw new ArgumentNullException(nameof(questions));
            _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
        }

        public async Task<StartQuizResult> Handle(StartQuizCommand cmd, CancellationToken ct = default)
        {
            if (cmd is null) throw new ArgumentNullException(nameof(cmd));
            if (cmd.QuestionCount <= 0) throw new ArgumentOutOfRangeException(nameof(cmd.QuestionCount));

            var questions = await _questions.GetRandomAsync(cmd.Category, cmd.Difficulty, cmd.QuestionCount, ct);

            var session = QuizSession.Create(cmd.QuestionCount);

            await _sessions.SaveAsync(session, ct);

            return new StartQuizResult(session.Id, questions);
        }
    }
}