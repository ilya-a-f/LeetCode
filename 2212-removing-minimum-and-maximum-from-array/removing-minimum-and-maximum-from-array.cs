public class Solution
{
    public int MinimumDeletions(int[] nums)
    {
        var (indexOfMin, indexOfMax) = (0, 0);

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] < nums[indexOfMin])
                indexOfMin = i;

            if (nums[i] > nums[indexOfMax])
                indexOfMax = i;
        }

        var left = Math.Min(indexOfMin, indexOfMax);
        var right = Math.Max(indexOfMin, indexOfMax);

        // remove each from nearest end
        var op1 = left + 1 + nums.Length - right;
        // remove both from back
        var op2 = nums.Length - left;
        // remove both from front
        var op3 = right + 1;

        return Math.Min(op1, Math.Min(op2, op3));
    }
}