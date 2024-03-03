public class Solution
{
    public string FrequencySort(string s)
    {
        var result =
            from c in s
            group c by c into gr
            let count = gr.Count()
            orderby count descending
            from ch in gr
            select ch;

        return string.Concat(result);
    }
}