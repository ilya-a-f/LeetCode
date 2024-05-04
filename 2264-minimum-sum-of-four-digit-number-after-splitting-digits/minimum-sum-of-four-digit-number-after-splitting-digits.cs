public class Solution
{
    public int MinimumSum(int num)
    {
        var digits = num.ToString().Order().ToArray();
        return int.Parse("" + digits[0] + digits[2]) + int.Parse("" + digits[1] + digits[3]);
    }
}