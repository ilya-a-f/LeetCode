public class Solution
{
    public int MaxLengthBetweenEqualCharacters(string s)
    {
        var result =
            from n in Enumerable.Range(0, s.Length)
            group n by s[n] into gr
            let distance = gr.Max() - gr.Min() - 1
            orderby distance descending
            select distance;

        return result.First();
    }
}