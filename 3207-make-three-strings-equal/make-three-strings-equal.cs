public class Solution
{
    public int FindMinimumOperations(string s1, string s2, string s3) =>
        s1.Zip(s2, s3).TakeWhile(p => p.Item1 == p.Item2 && p.Item2 == p.Item3).Count() switch
        {
            var n when n > 0 => s1.Length + s2.Length + s3.Length - 3 * n,
            _ => -1,
        };
}