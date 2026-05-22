using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Services;

public interface IQuizService
{
    Task<List<Quiz>> GetPublishedQuizzesAsync();
    Task<Quiz?> GetQuizByIdAsync(int id);
    Task<Quiz> CreateQuizAsync(Quiz quiz);
    Task UpdateQuizAsync(Quiz quiz);
    Task DeleteQuizAsync(int id);
    Task<List<Question>> GetQuestionsByQuizIdAsync(int quizId);
    Task<List<PlayerScore>> GetLeaderboardAsync(int quizId, int limit = 10);
}
