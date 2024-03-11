public class Solution
{
    public string CustomSortString(string order, string s)
    {
        var dic = Enumerable.Range(0, order.Length).ToDictionary(i => order[i]);
        return string.Concat(s.OrderBy(c => dic.GetValueOrDefault(c)));
    }
}