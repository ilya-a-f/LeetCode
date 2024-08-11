public class Solution
{
    public int FinalPositionOfSnake(int n, IList<string> commands) =>
        commands.Aggregate(0, (p, c) => c switch
        {
            "DOWN"  => (p / n + 1) * n + p % n,
            "UP"    => (p / n - 1) * n + p % n,
            "RIGHT" => p / n * n + p % n + 1,
            "LEFT"  => p / n * n + p % n - 1,
        });
}