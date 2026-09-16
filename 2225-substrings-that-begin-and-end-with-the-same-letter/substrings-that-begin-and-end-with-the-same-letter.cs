public class Solution
{
    public long NumberOfSubstrings(string s) =>
        s.CountBy(c => c).Sum(kv => 1L * kv.Value * (kv.Value - 1) / 2) + s.Length;
}