public class Solution
{
    public string StringShift(string s, int[][] shift)
    {
        var total = shift.Sum(s => s[1] * (s[0] == 0 ? 1 : -1));
        var start = (total % s.Length + s.Length) % s.Length;
        return (s + s).Substring(start, s.Length);
    }
}