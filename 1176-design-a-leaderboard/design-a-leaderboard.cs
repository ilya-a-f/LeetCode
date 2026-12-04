public class Leaderboard
{
    Dictionary<int, int> scores = [];

    public Leaderboard() { }

    public void AddScore(int playerId, int score)
    {
        scores[playerId] = scores.GetValueOrDefault(playerId) + score;
    }

    public int Top(int K)
    {
        return scores.Values.OrderDescending().Take(K).Sum();
    }

    public void Reset(int playerId)
    {
        scores.Remove(playerId);
    }
}