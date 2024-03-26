public class Solution
{
    public int RepeatedNTimes(int[] nums) => nums
        .GroupBy(num => num)
        .Where(gr => gr.Count() > 1)
        .Select(gr => gr.Key)
        .First();
}