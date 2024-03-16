public class Solution
{
    public int DominantIndex(int[] nums)
    {
        var indx = 0;
        var max1 = int.MinValue;
        var max2 = int.MinValue;

        for(var i = 0; i < nums.Length; i++)
        {
            max2 = Math.Max(max2, Math.Min(max1, nums[i]));
            max1 = Math.Max(max1, nums[i]);
            indx = nums[i] == max1 ? i : indx;
        }

        return max1 >= max2 * 2 ? indx : -1;
    }
}