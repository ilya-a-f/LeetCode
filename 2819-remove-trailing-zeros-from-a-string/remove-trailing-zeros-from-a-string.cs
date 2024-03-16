public class Solution
{
    public string RemoveTrailingZeros(string num) =>
        num.LastIndexOfAny("123456789".ToCharArray()) switch
        {
            -1 => num,
            var n => num.Substring(0, n + 1),
        };
}