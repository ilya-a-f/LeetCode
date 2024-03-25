public class Solution
{
    public int AverageValue(int[] nums) => (int)nums
        .Where(num => num % 2 == 0 && num % 3 == 0)
        .DefaultIfEmpty(0)
        .Average();
}