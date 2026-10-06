public class Solution
{
    public int MinRotations(int n, string s)
    {
        var result = 0;
        var prev = '0';
        var diff = 0;

        foreach (var curr in s)
        {
            var rot = GetRotation(curr, prev);
            var alt = GetRotation(s[^1], prev);
            diff = Math.Max(rot - alt, diff);
            result += rot;
            prev = curr;
        }

        return result - diff;

        int GetRotation(int curr, int prev)
        {
            var diff = Math.Abs(curr - prev);
            return Math.Min(diff, 10 - diff);
        }
    }
}