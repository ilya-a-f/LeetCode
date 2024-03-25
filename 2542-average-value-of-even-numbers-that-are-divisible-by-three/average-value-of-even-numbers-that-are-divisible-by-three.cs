public class Solution
{
    public int AverageValue(int[] nums) => (int)nums
        .Where((num, i) => num % 6 == 0)
        .DefaultIfEmpty(0)
        .Average();
}