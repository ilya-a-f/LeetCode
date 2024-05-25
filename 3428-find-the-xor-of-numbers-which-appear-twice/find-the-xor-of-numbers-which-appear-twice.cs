public class Solution
{
    public int DuplicateNumbersXOR(int[] nums) => nums
        .GroupBy(num => num)
        .Where(gr => gr.Count() == 2)
        .Aggregate(0, (acc, gr) => acc ^ gr.Key);
}