public class Solution
{
    public int SimilarPairs(string[] words)
    {
        var result =
            from word in words
            let mask = word.Aggregate(0, (mask, ch) => mask |= 1 << ch)
            group word by mask into gr
            let count = gr.Count()
            select count * (count - 1) / 2;

        return result.Sum();
    }
}