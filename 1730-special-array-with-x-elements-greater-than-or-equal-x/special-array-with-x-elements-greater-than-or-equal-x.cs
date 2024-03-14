public class Solution
{
    public int SpecialArray(int[] nums) => Enumerable.Range(1, nums.Length)
        .Where(x => x == nums.Count(num => num >= x))
        .FirstOrDefault(-1);
}