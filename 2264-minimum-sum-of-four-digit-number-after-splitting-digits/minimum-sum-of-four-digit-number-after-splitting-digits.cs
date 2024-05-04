public class Solution
{
    public int MinimumSum(int num)
    {
        var digits = num.ToString().Select(c => c - '0').Order().ToArray();
        return (digits[0] * 10 + digits[2]) + (digits[1] * 10 + digits[3]);
    }
}