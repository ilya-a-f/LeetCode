public class Solution
{
    public string LosingPlayer(int x, int y) =>
        int.IsOddInteger(Math.Min(x, y / 4)) ? "Alice" : "Bob";
}