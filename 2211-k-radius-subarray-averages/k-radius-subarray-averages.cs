public class Solution
{
    public int[] GetAverages(int[] nums, int k)
    {
        var sum = 0L;
        var size = 2L * k + 1;
        var result = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
        {
            result[i] = -1;
            sum += nums[i];

            if (i - size >= 0)
                sum -= nums[i - size];

            if (i - size + 1 >= 0)
                result[i - k] = (int)(sum / size);
        }

        return result;
    }
}