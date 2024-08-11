public class Solution
{
    public int FinalPositionOfSnake(int n, IList<string> commands) =>
        commands.Aggregate(0, (i, command) => command switch
        {
            "UP"    => i - n,
            "DOWN"  => i + n,
            "LEFT"  => i - 1,
            "RIGHT" => i + 1,
        });
}