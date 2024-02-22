public class Solution
{
    public string MaximumOddBinaryNumber(string s) =>
        new StringBuilder(s.Length)
            .Append('1', s.Count(c => c == '1') - 1)
            .Append('0', s.Count(c => c == '0'))
            .Append('1', 1)
            .ToString();
}