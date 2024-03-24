public class Solution
{
    public string DigitSum(string s, int k) => s.Length <= k ? s :
        DigitSum(string.Concat(s.Chunk(k).Select(a => a.Sum(c => c - '0'))), k);
}