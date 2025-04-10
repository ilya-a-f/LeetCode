public class Solution
{
    public int[] TransformArray(int[] nums)
    {
        var odd = 0;
        foreach (var num in nums)
            odd += num % 2;

        Array.Fill(nums, 0, 0, nums.Length - odd);
        Array.Fill(nums, 1, nums.Length - odd, odd);

        return nums;
    }
}