using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Services;

public class QuizService(AppDbContext dbContext) : IQuizService
{
    public async Task<List<Quiz>> GetPublishedQuizzesAsync()
    {
        return await dbContext.Quizzes
            .Where(q => q.IsPublished)
            .Include(q => q.Questions.OrderBy(question => question.Order))
            .ThenInclude(question => question.Answers.OrderBy(answer => answer.Order))
            .OrderBy(q => q.Title)
            .ToListAsync();
    }

    public async Task<Quiz?> GetQuizByIdAsync(int id)
    {
        return await dbContext.Quizzes
            .Include(q => q.Questions.OrderBy(question => question.Order))
            .ThenInclude(question => question.Answers.OrderBy(answer => answer.Order))
            .Include(q => q.Scores)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Quiz> CreateQuizAsync(Quiz quiz)
    {
        dbContext.Quizzes.Add(quiz);
        await dbContext.SaveChangesAsync();
        return quiz;
    }

    public async Task UpdateQuizAsync(Quiz quiz)
    {
        dbContext.Quizzes.Update(quiz);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteQuizAsync(int id)
    {
        var quiz = await dbContext.Quizzes.FindAsync(id);
        if (quiz is null)
        {
            return;
        }

        dbContext.Quizzes.Remove(quiz);
        await dbContext.SaveChangesAsync();
    }

    public async Task<List<Question>> GetQuestionsByQuizIdAsync(int quizId)
    {
        return await dbContext.Questions
            .Where(q => q.QuizId == quizId)
            .Include(q => q.Answers.OrderBy(answer => answer.Order))
            .OrderBy(q => q.Order)
            .ToListAsync();
    }

    public async Task<List<PlayerScore>> GetLeaderboardAsync(int quizId, int limit = 10)
    {
        return await dbContext.PlayerScores
            .Where(score => score.QuizId == quizId)
            .OrderByDescending(score => score.Score)
            .ThenBy(score => score.TimeTaken)
            .ThenBy(score => score.CompletedAt)
            .Take(limit)
            .ToListAsync();
    }
}
