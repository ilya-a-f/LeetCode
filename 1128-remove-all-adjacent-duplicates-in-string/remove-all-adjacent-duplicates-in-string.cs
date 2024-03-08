public class Solution
{
    public string RemoveDuplicates(string s) => s
        .Aggregate("", (acc, c) => acc.Length > 0 && acc[^1] == c ? acc[..^1] : acc + c);
}