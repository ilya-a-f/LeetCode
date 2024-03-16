public class Solution
{
    public bool HasAlternatingBits(int n) =>
        Convert.ToString(n, 2) switch
        {
            var s when s.Contains("00") || s.Contains("11") => false,
            _ => true,
        };
}