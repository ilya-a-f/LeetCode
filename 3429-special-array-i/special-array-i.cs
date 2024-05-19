public class Solution
{
    public bool IsArraySpecial(int[] nums) =>
        nums.Skip(1).Zip(nums).All(p => p.First % 2 != p.Second % 2);
}