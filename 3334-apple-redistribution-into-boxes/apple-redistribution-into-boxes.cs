public class Solution
{
    public int MinimumBoxes(int[] apple, int[] capacity)
    {
        var sum = apple.Sum();
        return capacity
            .OrderDescending()
            .TakeWhile(c => (sum > 0, sum -= c).Item1)
            .Count();
    }
}