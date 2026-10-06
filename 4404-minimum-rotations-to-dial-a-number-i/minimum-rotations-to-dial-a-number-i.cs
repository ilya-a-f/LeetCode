public class Solution
{
    public int MinRotations(string s)
    {
        var result = 0;
        var prev = '0';

        foreach (var curr in s)
        {
            var diff = Math.Abs(curr - prev);
            result += Math.Min(diff, 10 - diff);
            prev = curr;
        }

        return result;
    }
}