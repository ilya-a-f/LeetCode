public class Solution
{
    public int MaximumValue(string[] strs) =>
        strs.Max(str => str.All(c => char.IsDigit(c)) ? int.Parse(str) : str.Length);
}