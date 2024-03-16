public class Solution
{
    public string LargestGoodInteger(string num) =>
        Enumerable.Range(0, num.Length - 2)
            .Select(i => num.Substring(i, 3))
            .Where(s => s[0] == s[1] && s[1] == s[2])
            .MaxBy(s => int.Parse(s)) ?? string.Empty;
}