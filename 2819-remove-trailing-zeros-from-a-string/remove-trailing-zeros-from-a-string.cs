public class Solution
{
    public string RemoveTrailingZeros(string num) =>
        num.Substring(0, num.LastIndexOfAny("123456789".ToCharArray()) + 1);
}