public class Solution
{
    public int MostFrequentEven(int[] nums) =>
    (
        from num in nums
        where int.IsEvenInteger(num)
        group num by num into gr
        orderby gr.Count() descending, gr.Key
        select gr.Key
    ).FirstOrDefault(-1);
}