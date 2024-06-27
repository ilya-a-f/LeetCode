public class Solution
{
    public int[] FindIndices(int[] nums, int indexDifference, int valueDifference)
    {
        var minVal = int.MaxValue;
        var maxVal = int.MinValue;
        var minIdx = 0;
        var maxIdx = 0;

        for (int i = indexDifference; i < nums.Length; i++)
        {
            var j = i - indexDifference;

            if (nums[j] < minVal)
                (minVal, minIdx) = (nums[j], j);
            
            if (nums[j] > maxVal)
                (maxVal, maxIdx) = (nums[j], j);


            if (nums[i] - minVal >= valueDifference)
                return [i, minIdx];

            if (maxVal - nums[i] >= valueDifference)
                return [i, maxIdx];
        }

        return [-1, -1];
    }
}