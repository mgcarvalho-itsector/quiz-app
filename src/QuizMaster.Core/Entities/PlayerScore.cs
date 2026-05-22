namespace QuizMaster.Core.Entities;

public class PlayerScore
{
    public int Id { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int Score { get; set; }
    public int TimeTaken { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public int QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
}
