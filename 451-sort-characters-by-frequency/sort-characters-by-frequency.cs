public class Solution
{
    public string FrequencySort(string s)
    {
        var result =
            from c in s
            group c by c into g
            let n = g.Count()
            orderby n descending
            from c in g select c;

        return string.Concat(result);
    }
}