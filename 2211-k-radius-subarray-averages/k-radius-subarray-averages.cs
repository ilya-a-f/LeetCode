public class Solution
{
    public int[] GetAverages(int[] nums, int k)
    {
        if (k == 0)
            return nums;

        var sum = 0L;
        var prefix = Array.ConvertAll(nums, num => sum += num);
        var result = new int[nums.Length];

        //Console.WriteLine(string.Join(",", prefix));

        for (var i = 0; i < nums.Length; i++)
        {
            if (i >= k && i < nums.Length - k)
                result[i] = (int)((prefix[i + k] - prefix[i - k] + nums[i - k])/(2* k + 1));
            else
                result[i] = -1;
        }


        return result;
    }
}