public class Solution
{
    public int[] GetAverages(int[] nums, int k)
    {
        if (k == 0)
            return nums;

        var result = new int[nums.Length];
        Array.Fill(result, -1);
        var sum = 0L;
        var size = 2L * k + 1;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];

            if (i - size >= 0)
                sum -= nums[i - size];

            if (i - size + 1 >= 0)
                result[i - k] = (int)(sum / size);
        }

        return result;
    }
}