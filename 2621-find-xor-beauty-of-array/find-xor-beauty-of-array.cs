public class Solution
{
    public int XorBeauty(int[] nums) =>
        nums.Aggregate((acc, num) => acc ^ num);
}