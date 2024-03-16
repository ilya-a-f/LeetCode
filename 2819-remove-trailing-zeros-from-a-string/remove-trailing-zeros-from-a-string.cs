public class Solution
{
    static char[] nonZeros = "123456789".ToCharArray();

    public string RemoveTrailingZeros(string num) =>
        num.Substring(0, num.LastIndexOfAny(nonZeros) + 1);
}