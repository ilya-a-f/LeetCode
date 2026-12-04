public class Leaderboard
{
    static readonly IComparer<int> DescComparer =
        Comparer<int>.Create((a, b) => b - a);

    Dictionary<int, int> player2score = new();
    SortedDictionary<int, int> scores = new(DescComparer);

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
        var topKSum = 0;

        foreach (var (score, count) in scores)
        {
            var take = Math.Min(count, k);
            topKSum += take * score;
            if ((k -= take) == 0)
                break;
        }

        return topKSum;
    }

    public void Reset(int playerId)
    {
        player2score.Remove(playerId, out var score);

        if (score != 0 && --scores[score] == 0)
            scores.Remove(score);
    }
}