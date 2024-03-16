public class Solution
{
    public string RemoveTrailingZeros(ReadOnlySpan<char> num) =>
        num[^1] == '0' ? RemoveTrailingZeros(num[0..^1]) : new string(num);
}