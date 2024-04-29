public class Solution
{
    public int FindMinimumOperations(string s1, string s2, string s3) =>
        s1.Zip(s2, s3).TakeWhile(p => p.First == p.Second && p.Second == p.Third).Count() switch
        {
            0 => -1,
            var len => s1.Length + s2.Length + s3.Length - 3 * len,
        };
}