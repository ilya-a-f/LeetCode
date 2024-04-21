public class Solution
{
    public int ArithmeticTriplets(int[] nums, int diff)
    {
        var set = nums.ToHashSet();
        return set.Count(num => set.Contains(num - diff) && set.Contains(num + diff));
    }
}