public class Solution
{
    public int MostFrequentEven(int[] nums) => nums
        .Where(int.IsEvenInteger)
        .GroupBy(num => num)
        .MaxBy(gr => (gr.Count(), -gr.Key))?.Key ?? -1;
}