using Microsoft.EntityFrameworkCore;
using QuizMaster.Core.Entities;

namespace QuizMaster.Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<PlayerScore> PlayerScores => Set<PlayerScore>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=quizmaster.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Quiz>()
            .HasMany(q => q.Questions)
            .WithOne(q => q.Quiz)
            .HasForeignKey(q => q.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Quiz>()
            .HasMany(q => q.Scores)
            .WithOne(s => s.Quiz)
            .HasForeignKey(s => s.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Question>()
            .HasMany(q => q.Answers)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Quiz>().HasData(
            new Quiz
            {
                Id = 1,
                Title = "General Knowledge",
                Description = "A mix of everyday facts and trivia.",
                Category = "General",
                IsPublished = true,
                CreatedAt = seedDate
            },
            new Quiz
            {
                Id = 2,
                Title = "History 101",
                Description = "Test your knowledge of major historical events.",
                Category = "History",
                IsPublished = true,
                CreatedAt = seedDate.AddDays(1)
            },
            new Quiz
            {
                Id = 3,
                Title = "Math Challenge",
                Description = "Sharpen your math skills with quick problems.",
                Category = "Math",
                IsPublished = true,
                CreatedAt = seedDate.AddDays(2)
            });

        modelBuilder.Entity<Question>().HasData(
            new Question { Id = 1, QuizId = 1, Text = "What is the capital of France?", Type = QuestionType.MultipleChoice, Points = 10, Order = 1 },
            new Question { Id = 2, QuizId = 1, Text = "Which planet is known as the Red Planet?", Type = QuestionType.MultipleChoice, Points = 10, Order = 2 },
            new Question { Id = 3, QuizId = 1, Text = "The Pacific Ocean is the largest ocean on Earth.", Type = QuestionType.TrueFalse, Points = 10, Order = 3 },
            new Question { Id = 4, QuizId = 2, Text = "In which year did World War II end?", Type = QuestionType.MultipleChoice, Points = 10, Order = 1 },
            new Question { Id = 5, QuizId = 2, Text = "Who was the first President of the United States?", Type = QuestionType.MultipleChoice, Points = 10, Order = 2 },
            new Question { Id = 6, QuizId = 2, Text = "The Roman Empire fell before the Middle Ages began.", Type = QuestionType.TrueFalse, Points = 10, Order = 3 },
            new Question { Id = 7, QuizId = 3, Text = "What is 12 × 8?", Type = QuestionType.MultipleChoice, Points = 10, Order = 1 },
            new Question { Id = 8, QuizId = 3, Text = "A right angle measures 90 degrees.", Type = QuestionType.TrueFalse, Points = 10, Order = 2 });

        modelBuilder.Entity<Answer>().HasData(
            new Answer { Id = 1, QuestionId = 1, Text = "Paris", IsCorrect = true, Order = 1 },
            new Answer { Id = 2, QuestionId = 1, Text = "Madrid", IsCorrect = false, Order = 2 },
            new Answer { Id = 3, QuestionId = 1, Text = "Rome", IsCorrect = false, Order = 3 },
            new Answer { Id = 4, QuestionId = 2, Text = "Mars", IsCorrect = true, Order = 1 },
            new Answer { Id = 5, QuestionId = 2, Text = "Venus", IsCorrect = false, Order = 2 },
            new Answer { Id = 6, QuestionId = 2, Text = "Jupiter", IsCorrect = false, Order = 3 },
            new Answer { Id = 7, QuestionId = 3, Text = "True", IsCorrect = true, Order = 1 },
            new Answer { Id = 8, QuestionId = 3, Text = "False", IsCorrect = false, Order = 2 },
            new Answer { Id = 9, QuestionId = 4, Text = "1945", IsCorrect = true, Order = 1 },
            new Answer { Id = 10, QuestionId = 4, Text = "1939", IsCorrect = false, Order = 2 },
            new Answer { Id = 11, QuestionId = 4, Text = "1950", IsCorrect = false, Order = 3 },
            new Answer { Id = 12, QuestionId = 5, Text = "George Washington", IsCorrect = true, Order = 1 },
            new Answer { Id = 13, QuestionId = 5, Text = "Thomas Jefferson", IsCorrect = false, Order = 2 },
            new Answer { Id = 14, QuestionId = 5, Text = "Abraham Lincoln", IsCorrect = false, Order = 3 },
            new Answer { Id = 15, QuestionId = 6, Text = "True", IsCorrect = false, Order = 1 },
            new Answer { Id = 16, QuestionId = 6, Text = "False", IsCorrect = true, Order = 2 },
            new Answer { Id = 17, QuestionId = 7, Text = "96", IsCorrect = true, Order = 1 },
            new Answer { Id = 18, QuestionId = 7, Text = "108", IsCorrect = false, Order = 2 },
            new Answer { Id = 19, QuestionId = 7, Text = "88", IsCorrect = false, Order = 3 },
            new Answer { Id = 20, QuestionId = 8, Text = "True", IsCorrect = true, Order = 1 },
            new Answer { Id = 21, QuestionId = 8, Text = "False", IsCorrect = false, Order = 2 });

        modelBuilder.Entity<PlayerScore>().HasData(
            new PlayerScore { Id = 1, QuizId = 1, PlayerName = "Alice", Score = 30, TimeTaken = 85, CompletedAt = seedDate.AddDays(10) },
            new PlayerScore { Id = 2, QuizId = 1, PlayerName = "Bob", Score = 20, TimeTaken = 95, CompletedAt = seedDate.AddDays(11) },
            new PlayerScore { Id = 3, QuizId = 2, PlayerName = "Charlie", Score = 20, TimeTaken = 120, CompletedAt = seedDate.AddDays(12) },
            new PlayerScore { Id = 4, QuizId = 2, PlayerName = "Diana", Score = 30, TimeTaken = 110, CompletedAt = seedDate.AddDays(13) },
            new PlayerScore { Id = 5, QuizId = 3, PlayerName = "Ethan", Score = 20, TimeTaken = 60, CompletedAt = seedDate.AddDays(14) });
    }
}
