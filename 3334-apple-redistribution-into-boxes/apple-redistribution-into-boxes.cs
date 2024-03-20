public class Solution
{
    public int MinimumBoxes(int[] apple, int[] capacity)
    {
        var sum = apple.Sum();
        return capacity
            .OrderDescending()
            .TakeWhile(c => (sum -= c) > 0)
            .Count() + 1;
    }
}