public class Solution
{
    public string FrequencySort(string s)
    {
        var result =
            from c in s
            group c by c into gr
            let chr = gr.Key
            let cnt = gr.Count()
            orderby cnt descending, chr
            select new string(chr, cnt);

        return new StringBuilder().AppendJoin("", result).ToString();
    }
}