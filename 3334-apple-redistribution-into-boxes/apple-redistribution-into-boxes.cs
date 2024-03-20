public class Solution
{
    public int MinimumBoxes(int[] apple, int[] capacity)
    {
        var sum = apple.Sum();
        return capacity
            .OrderDescending()
            .TakeWhile(c =>
            {
                var res = sum > 0;
                sum -= c;
                return res;
            })
            .Count();
    }
}