public class Solution
{
    public int MinRotations(int n, string s)
    {
        var prev = '0';
        var result = 0;
        var maxDiff = 0;

        foreach (var curr in s)
        {
            var rot = GetRotation(prev, curr);
            var alt = GetRotation(prev, s[^1]);
            maxDiff = Math.Max(rot - alt, maxDiff);
            result += rot;
            prev = curr;
        }

        return result - maxDiff;

        static int GetRotation(int prev, int curr)
        {
            var abs = Math.Abs(prev - curr);
            return Math.Min(abs, 10 - abs);
        }
    }
}