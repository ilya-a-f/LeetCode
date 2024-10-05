public class Solution
{
    public bool AreNumbersAscending(string s, int p = 0) =>
        s.Split().All(w => !int.TryParse(w, out var n) || p < (p = n));
}