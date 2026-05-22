namespace QuizMaster.Core.Entities;

public enum QuestionType
{
    MultipleChoice,
    TrueFalse
}

public class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Points { get; set; } = 10;
    public int Order { get; set; }
    public int QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public List<Answer> Answers { get; set; } = new();
}
