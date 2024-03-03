public class Solution
{
    public string FrequencySort(string s)
    {
        var result =
            from c in s
            group c by c into g
            orderby g.Count() descending
            select new string(g.Key, g.Count());

        return string.Concat(result);
    }
}