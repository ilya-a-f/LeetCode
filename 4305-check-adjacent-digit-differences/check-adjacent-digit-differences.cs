public class Solution
{
    public bool IsAdjacentDiffAtMostTwo(string s) =>
        s.Skip(1).Zip(s, (a, b) => a - b).All(d => Math.Abs(d) <= 2);
}