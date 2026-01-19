using Microsoft.Extensions.DependencyInjection;
using QuizBattle.Application.Interfaces;
using QuizBattle.Application.Services;
using QuizBattle.Application.Features.StartSession;
using QuizBattle.Application.Features.AnswerQuestion;
using QuizBattle.Application.Features.FinishSession;

namespace QuizBattle.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServicesDI(this IServiceCollection services)
        {
            // Application services
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<ISessionService, SessionService>();

            // Handlers used by SessionService
            services.AddScoped<StartQuizHandler>();
            services.AddScoped<AnswerQuestionHandler>();
            services.AddScoped<FinishQuizHandler>();

            return services;
        }
    }
}