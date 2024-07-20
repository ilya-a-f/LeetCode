public class Solution
{
    public string LosingPlayer(int x, int y)
    {
        var turns = Math.Min(x, y / 4);
        return int.IsOddInteger(turns) ? "Alice" : "Bob";
    }
}