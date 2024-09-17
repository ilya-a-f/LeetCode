public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();

        if (max - min + 1 != nums.Length)
            return false;

        var marked = new bool[nums.Length];

        foreach (var num in nums)
        {
            var idx = num - min;

            if (idx >= nums.Length || marked[idx])
                return false;

            marked[idx] = true;
        }

        return true;
    }
}