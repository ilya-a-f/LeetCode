public class Solution
{
    public int[] TopKFrequent(int[] nums, int k)
    {
        var result =
            from num in nums
            group num by num into gr
            let num = gr.Key
            let freq = gr.Count()
            orderby freq descending, num
            select num;

        return result.Take(k).ToArray();
    }
}