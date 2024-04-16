public class Solution
{
    public int MostFrequentEven(int[] nums) => nums
        .Where(int.IsEvenInteger)
        .GroupBy(num => num)
        .OrderByDescending(gr => gr.Count())
        .ThenBy(gr => gr.Key)
        .Select(gr => gr.Key)
        .FirstOrDefault(-1);
}