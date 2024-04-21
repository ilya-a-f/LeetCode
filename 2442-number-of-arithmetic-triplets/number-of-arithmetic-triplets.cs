public class Solution
{
    private HashSet<int> set = new();

    public int ArithmeticTriplets(int[] nums, int diff) =>
        nums.Count(num =>
        {
            set.Add(num);
            return set.Contains(num - diff) && set.Contains(num - 2 * diff);
        });
}