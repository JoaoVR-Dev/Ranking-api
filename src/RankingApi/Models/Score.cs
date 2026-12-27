namespace RankingApi.Models;

public class Score
{
    public int Id { get; private set; }
    public int Points { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public int PlayerId { get; private set; }
    public Player Player { get; private set; } = null!;

    public Score(int playerId, int points)
    {
        PlayerId = playerId;
        Points = points;
        CreatedAt = DateTime.UtcNow;
    }
}