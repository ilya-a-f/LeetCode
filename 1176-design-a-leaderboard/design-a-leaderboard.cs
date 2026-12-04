public class Leaderboard
{
    static readonly IComparer<int> Comparer =
        Comparer<int>.Create((a, b) => b - a);

    SortedDictionary<int, int> scores = new(Comparer);
    Dictionary<int, int> player2score = [];

    public Leaderboard() { }

    public void AddScore(int playerId, int score)
    {
        var prev = player2score.GetValueOrDefault(playerId);
        var next = player2score[playerId] = prev + score;

        if (prev != 0 && --scores[prev] == 0)
            scores.Remove(prev);

        if (!scores.TryAdd(next, 1))
            scores[next] += 1;
    }

    public int Top(int k)
    {
        var topScore = 0;
        
        foreach (var (score, count) in scores)
        {
            var take = Math.Min(count, k);
            k -= take;
            topScore += take * score;
            if (k == 0)
                break;
        }

        return topScore;
    }

    public void Reset(int playerId)
    {
        player2score.Remove(playerId, out var score);

        if (score != 0 && --scores[score] == 0)
            scores.Remove(score);
    }
}