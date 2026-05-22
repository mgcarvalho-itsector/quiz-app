using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Services;

public interface IScoringService
{
    Task<PlayerScore> SubmitAnswersAsync(int quizId, string playerName, Dictionary<int, int> answers, int timeTaken);
    int CalculateScore(Dictionary<int, int> answers, Dictionary<int, Question> questionsById);
}
