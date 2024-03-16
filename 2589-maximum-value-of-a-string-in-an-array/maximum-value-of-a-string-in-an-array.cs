public class Solution
{
    public int MaximumValue(string[] strs) =>
        strs.Max(str => str.All(char.IsDigit) ? int.Parse(str) : str.Length);
}