using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;
using QuizMaster.Core.Services;

namespace QuizMaster.UnitTests;

public class ScoringServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly ScoringService _service;

    public ScoringServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _service = new ScoringService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task SubmitAnswersAsync_AllCorrect_MaxScore()
    {
        var quiz = await SeedScoringQuizAsync();
        var answers = quiz.Questions.ToDictionary(
            question => question.Id,
            question => question.Answers.Single(answer => answer.IsCorrect).Id);

        var result = await _service.SubmitAnswersAsync(quiz.Id, "Alice", answers, 42);

        Assert.Equal(30, result.Score);
        Assert.Equal(quiz.Id, result.QuizId);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public async Task SubmitAnswersAsync_PartialCorrect_PartialScore()
    {
        var quiz = await SeedScoringQuizAsync();
        var firstQuestion = quiz.Questions.Single(question => question.Order == 1);
        var secondQuestion = quiz.Questions.Single(question => question.Order == 2);
        var answers = new Dictionary<int, int>
        {
            [firstQuestion.Id] = firstQuestion.Answers.Single(answer => answer.IsCorrect).Id,
            [secondQuestion.Id] = secondQuestion.Answers.Single(answer => !answer.IsCorrect).Id
        };

        var result = await _service.SubmitAnswersAsync(quiz.Id, "Bob", answers, 58);

        Assert.Equal(firstQuestion.Points, result.Score);
    }

    [Fact]
    public async Task SubmitAnswersAsync_AllWrong_ZeroScore()
    {
        var quiz = await SeedScoringQuizAsync();
        var answers = quiz.Questions.ToDictionary(
            question => question.Id,
            question => question.Answers.Single(answer => !answer.IsCorrect).Id);

        var result = await _service.SubmitAnswersAsync(quiz.Id, "Charlie", answers, 77);

        Assert.Equal(0, result.Score);
    }

    [Fact]
    public async Task SubmitAnswersAsync_PersistsPlayerScore()
    {
        var quiz = await SeedScoringQuizAsync();
        var answers = quiz.Questions.ToDictionary(
            question => question.Id,
            question => question.Answers.Single(answer => answer.IsCorrect).Id);

        var result = await _service.SubmitAnswersAsync(quiz.Id, "Dana", answers, 33);
        _context.ChangeTracker.Clear();

        var persistedScore = await _context.PlayerScores.SingleAsync(score => score.Id == result.Id);

        Assert.Equal("Dana", persistedScore.PlayerName);
        Assert.Equal(quiz.Id, persistedScore.QuizId);
        Assert.Equal(30, persistedScore.Score);
        Assert.Equal(33, persistedScore.TimeTaken);
        Assert.True(persistedScore.CompletedAt <= DateTime.UtcNow);
    }

    private async Task<Quiz> SeedScoringQuizAsync()
    {
        var quiz = new Quiz
        {
            Title = $"Scoring Quiz {Guid.NewGuid()}",
            Description = "Quiz for scoring tests",
            Category = "Unit Test",
            IsPublished = true,
            Questions =
            [
                new Question
                {
                    Text = "Capital of Portugal?",
                    Type = QuestionType.MultipleChoice,
                    Points = 10,
                    Order = 1,
                    Answers =
                    [
                        new Answer { Text = "Lisbon", IsCorrect = true, Order = 1 },
                        new Answer { Text = "Porto", IsCorrect = false, Order = 2 }
                    ]
                },
                new Question
                {
                    Text = "2 + 2 = ?",
                    Type = QuestionType.MultipleChoice,
                    Points = 20,
                    Order = 2,
                    Answers =
                    [
                        new Answer { Text = "4", IsCorrect = true, Order = 1 },
                        new Answer { Text = "5", IsCorrect = false, Order = 2 }
                    ]
                }
            ]
        };

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        return await _context.Quizzes
            .Include(savedQuiz => savedQuiz.Questions.OrderBy(question => question.Order))
            .ThenInclude(question => question.Answers.OrderBy(answer => answer.Order))
            .SingleAsync(savedQuiz => savedQuiz.Id == quiz.Id);
    }
}
