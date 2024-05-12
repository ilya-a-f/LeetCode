public class Solution
{
    public int FindPermutationDifference(string s, string t) =>
        s.Sum(c => Math.Abs(s.IndexOf(c) - t.IndexOf(c)));
}