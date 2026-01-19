using QuizBattle.Application.Interfaces;
using QuizBattle.Domain;

namespace QuizBattle.Application.Features.AnswerQuestion
{
    public sealed class AnswerQuestionHandler
    {
        private readonly IQuestionRepository _questions;
        private readonly ISessionRepository _sessions;

        public AnswerQuestionHandler(IQuestionRepository questions, ISessionRepository sessions)
        {
            _questions = questions ?? throw new ArgumentNullException(nameof(questions));
            _sessions = sessions ?? throw new ArgumentNullException(nameof(sessions));
        }

        public async Task<AnswerQuestionResult> Handle(AnswerQuestionCommand cmd, CancellationToken ct = default)
        {
            if (cmd is null) throw new ArgumentNullException(nameof(cmd));
            if (cmd.SessionId == Guid.Empty) throw new ArgumentException("SessionId is required.", nameof(cmd.SessionId));
            if (string.IsNullOrWhiteSpace(cmd.QuestionCode)) throw new ArgumentException("QuestionCode is required.", nameof(cmd.QuestionCode));
            if (string.IsNullOrWhiteSpace(cmd.SelectedChoiceCode)) throw new ArgumentException("SelectedChoiceCode is required.", nameof(cmd.SelectedChoiceCode));

            var session = await _sessions.GetByIdAsync(cmd.SessionId, ct) ?? throw new DomainException($"Session '{cmd.SessionId}' hittades inte.");

            var question = await _questions.GetByCodeAsync(cmd.QuestionCode, ct) ?? throw new DomainException($"Question '{cmd.QuestionCode}' hittades inte.");

            // Detta kommer kasta DomainException om svaret inte är giltigt eller sessionen är avslutad
            session.SubmitAnswer(question, cmd.SelectedChoiceCode, DateTime.UtcNow);

            await _sessions.UpdateAsync(session, ct);

            var isCorrect = question.IsCorrect(cmd.SelectedChoiceCode);
            return new AnswerQuestionResult(isCorrect);
        }
    }
}