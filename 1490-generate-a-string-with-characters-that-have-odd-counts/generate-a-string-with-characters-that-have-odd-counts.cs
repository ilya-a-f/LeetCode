public class Solution
{
    public string GenerateTheString(int n) => new StringBuilder()
        .Append('a', n - 1)
        .Append(int.IsOddInteger(n) ? 'a' : 'b')
        .ToString();
}