public class Solution
{
    public string LargestGoodInteger(string num) =>
        Enumerable.Range(0, num.Length - 2)
            .Where(i => num[i] == num[i+1] && num[i] == num[i+2])
            .Select(i => num.Substring(i, 3))
            .Max(Comparer<string>.Create((x, y) => x.CompareTo(y))) ?? string.Empty;
}