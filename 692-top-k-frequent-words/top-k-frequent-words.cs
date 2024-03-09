public class Solution
{
    public IList<string> TopKFrequent(string[] words, int k)
    {
        var result =
            from word in words
            group word by word into gr
            let word = gr.Key
            let freq = gr.Count()
            orderby freq descending, word
            select word;

        return result.Take(k).ToList();
    }
}