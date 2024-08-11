public class Solution
{
    public int FinalPositionOfSnake(int n, IList<string> commands) =>
        commands.Sum(c => c[0] switch
        {
            'U' => -n,
            'D' => +n,
            'L' => -1,
            'R' => +1,
        });
}