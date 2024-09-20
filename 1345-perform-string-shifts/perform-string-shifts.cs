public class Solution
{
    public string StringShift(string s, int[][] shift)
    {
        var total = shift.Sum(s => (s[0] == 0 ? 1 : -1) * s[1]);
        total %= s.Length;
        total += s.Length;
        total %= s.Length;
        return (s + s).Substring(total, s.Length);

    }
}