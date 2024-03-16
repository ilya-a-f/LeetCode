public class Solution
{
    public string LargestGoodInteger(string num) =>
        Enumerable.Range(0, 10)
            .Reverse()
            .Select(d => new string((char)(d + '0'), 3))
            .FirstOrDefault(num.Contains) ?? string.Empty;
}