public class Solution
{
    public int ArithmeticTriplets(int[] nums, int diff)
    {
        var set = nums.ToHashSet();
        return set.Count(d => set.Contains(d - diff) && set.Contains(d + diff));
    }
}