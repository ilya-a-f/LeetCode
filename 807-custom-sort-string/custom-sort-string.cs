public class Solution
{
    public string CustomSortString(string order, string s)
    {
        var dict = Enumerable.Range(0, order.Length)
            .ToDictionary(i => order[i], i => i);

        return string.Concat(s.OrderBy(c => dict.GetValueOrDefault(c)));
    }
}