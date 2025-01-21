public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();

        if (max - min + 1 != nums.Length)
            return false;

        var marked = new BitArray(nums.Length);

        foreach (var num in nums)
        {
            if (!(marked[num - min] ^= true))
                return false;
        }

        return true;
    }
}