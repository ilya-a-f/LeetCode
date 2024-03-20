public class Solution
{
    public int MinimumBoxes(int[] apple, int[] capacity)
    {
        var sum = apple.Sum();
        return capacity.OrderDescending().Count(c => (sum -= c) > 0) + 1;
    }
}