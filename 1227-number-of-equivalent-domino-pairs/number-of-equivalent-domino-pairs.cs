public class Solution
{
    public int NumEquivDominoPairs(int[][] dominoes) =>
    (
        from d in dominoes
        group d by 1 << d[0] | 1 << d[1] into gr
        let count = gr.Count()
        select count * (count - 1) / 2
    ).Sum();
}