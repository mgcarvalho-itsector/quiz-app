using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Services;

public class ScoringService(AppDbContext dbContext) : IScoringService
{
    public async Task<PlayerScore> SubmitAnswersAsync(int quizId, string playerName, Dictionary<int, int> answers, int timeTaken)
    {
        var quiz = await dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == quizId);

        if (quiz is null)
        {
            throw new InvalidOperationException($"Quiz with id {quizId} was not found.");
        }

        var questionsById = quiz.Questions.ToDictionary(question => question.Id);
        var score = CalculateScore(answers, questionsById);

        var playerScore = new PlayerScore
        {
            PlayerName = playerName,
            QuizId = quizId,
            Score = score,
            TimeTaken = timeTaken,
            CompletedAt = DateTime.UtcNow
        };

        dbContext.PlayerScores.Add(playerScore);
        await dbContext.SaveChangesAsync();

        return playerScore;
    }

    public int CalculateScore(Dictionary<int, int> answers, Dictionary<int, Question> questionsById)
    {
        var score = 0;

        foreach (var (questionId, selectedAnswerId) in answers)
        {
            if (!questionsById.TryGetValue(questionId, out var question))
            {
                continue;
            }

            var isCorrectAnswer = question.Answers.Any(answer => answer.IsCorrect && answer.Id == selectedAnswerId);
            if (isCorrectAnswer)
            {
                score += question.Points;
            }
        }

        return score;
    }
}
