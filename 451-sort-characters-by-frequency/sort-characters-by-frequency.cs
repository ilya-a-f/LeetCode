public class Solution
{
    public string FrequencySort(string s)
    {
        var result =
            from c in s
            group c by c into gr
            let ch = gr.Key
            let count = gr.Count()
            orderby count descending, ch
            select new string(ch, count);

        return string.Concat(result);        
    }
}