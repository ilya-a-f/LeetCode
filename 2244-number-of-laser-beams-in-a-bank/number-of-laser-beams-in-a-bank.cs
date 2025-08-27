public class Solution
{
    public int NumberOfBeams(string[] bank, int prev = 0) => bank
        .Select(r => r.Sum(c => c - '0'))
        .Where(s => s != 0)
        .Sum(s => prev * (prev = s));
}