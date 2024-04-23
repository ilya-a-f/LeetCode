public class Solution
{
    public int[] FrequencySort(int[] nums) => nums
        .GroupBy(num => num)
        .OrderBy(gr => gr.Count())
        .ThenByDescending(gr => gr.Key)
        .SelectMany(gr => gr)
        .ToArray();
}