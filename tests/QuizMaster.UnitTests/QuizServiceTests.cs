using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Data;
using QuizMaster.Core.Entities;
using QuizMaster.Core.Services;

namespace QuizMaster.UnitTests;

public class QuizServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly QuizService _service;

    public QuizServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _service = new QuizService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetPublishedQuizzesAsync_ReturnsOnlyPublished()
    {
        var publishedQuiz = new Quiz
        {
            Title = "Published Quiz",
            Description = "Visible quiz",
            Category = "Unit Test",
            IsPublished = true
        };
        var unpublishedQuiz = new Quiz
        {
            Title = "Draft Quiz",
            Description = "Hidden quiz",
            Category = "Unit Test",
            IsPublished = false
        };

        _context.Quizzes.AddRange(publishedQuiz, unpublishedQuiz);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var quizzes = await _service.GetPublishedQuizzesAsync();

        Assert.Contains(quizzes, quiz => quiz.Id == publishedQuiz.Id);
        Assert.DoesNotContain(quizzes, quiz => quiz.Id == unpublishedQuiz.Id);
        Assert.All(quizzes, quiz => Assert.True(quiz.IsPublished));
    }

    [Fact]
    public async Task GetQuizByIdAsync_IncludesQuestionsAndAnswers()
    {
        var quiz = BuildQuiz(
            "Science Quiz",
            true,
            ("First Question", 1, 10, new[] { ("Wrong", false, 2), ("Correct", true, 1) }),
            ("Second Question", 2, 5, new[] { ("False", false, 2), ("True", true, 1) }));

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        var loadedQuiz = await _service.GetQuizByIdAsync(quiz.Id);

        Assert.NotNull(loadedQuiz);
        Assert.Equal(2, loadedQuiz.Questions.Count);
        Assert.Collection(
            loadedQuiz.Questions,
            firstQuestion =>
            {
                Assert.Equal("First Question", firstQuestion.Text);
                Assert.Equal(2, firstQuestion.Answers.Count);
                Assert.Collection(
                    firstQuestion.Answers,
                    firstAnswer => Assert.Equal("Correct", firstAnswer.Text),
                    secondAnswer => Assert.Equal("Wrong", secondAnswer.Text));
            },
            secondQuestion =>
            {
                Assert.Equal("Second Question", secondQuestion.Text);
                Assert.Equal(2, secondQuestion.Answers.Count);
                Assert.Collection(
                    secondQuestion.Answers,
                    firstAnswer => Assert.Equal("True", firstAnswer.Text),
                    secondAnswer => Assert.Equal("False", secondAnswer.Text));
            });
    }

    [Fact]
    public async Task CreateQuizAsync_PersistsAndReturnsWithId()
    {
        var quiz = new Quiz
        {
            Title = "Created Quiz",
            Description = "Created in unit test",
            Category = "Unit Test",
            IsPublished = true
        };

        var createdQuiz = await _service.CreateQuizAsync(quiz);

        Assert.True(createdQuiz.Id > 0);

        var persistedQuiz = await _context.Quizzes.FindAsync(createdQuiz.Id);
        Assert.NotNull(persistedQuiz);
        Assert.Equal("Created Quiz", persistedQuiz.Title);
    }

    [Fact]
    public async Task DeleteQuizAsync_RemovesQuiz()
    {
        var quiz = new Quiz
        {
            Title = "Quiz To Delete",
            Description = "Delete me",
            Category = "Unit Test",
            IsPublished = false
        };

        _context.Quizzes.Add(quiz);
        await _context.SaveChangesAsync();

        await _service.DeleteQuizAsync(quiz.Id);

        var deletedQuiz = await _context.Quizzes.FindAsync(quiz.Id);
        Assert.Null(deletedQuiz);
    }

    private static Quiz BuildQuiz(
        string title,
        bool isPublished,
        params (string Text, int Order, int Points, (string Text, bool IsCorrect, int Order)[] Answers)[] questions)
    {
        return new Quiz
        {
            Title = title,
            Description = $"{title} description",
            Category = "Unit Test",
            IsPublished = isPublished,
            Questions = questions.Select(question => new Question
            {
                Text = question.Text,
                Type = QuestionType.MultipleChoice,
                Points = question.Points,
                Order = question.Order,
                Answers = question.Answers.Select(answer => new Answer
                {
                    Text = answer.Text,
                    IsCorrect = answer.IsCorrect,
                    Order = answer.Order
                }).ToList()
            }).ToList()
        };
    }
}
