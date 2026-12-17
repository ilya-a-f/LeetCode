public class Solution
{
    public int LongestArithmetic(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefix = new int[n];
        var suffix = new int[n];
        prefix[0] = suffix[^1] = 1;        

        for (var i = 1; i < n; i++)
        {
            if (i - 2 >= 0 &&
                nums[i - 2] - nums[i - 1] ==
                nums[i - 1] - nums[i - 0])
                prefix[i] = prefix[i - 1] + 1;
            else
                prefix[i] = 2;
        }

        for (var i = n - 2; i >= 0; i--)
        {
            if (i + 2 < n &&
                nums[i + 2] - nums[i + 1] ==
                nums[i + 1] - nums[i + 0])
                suffix[i] = suffix[i + 1] + 1;
            else
                suffix[i] = 2;
        }

        //Console.WriteLine(string.Join(",", prefix));
        //Console.WriteLine(string.Join(",", suffix));

        for (var i = 0; i < n; i++)
        {
            result = Math.Max(result, prefix[i]);

            if (i > 0)
                result = Math.Max(result, suffix[i] + 1);

            if (i < n - 1)
                result = Math.Max(result, prefix[i] + 1);

            if (i > 0 && i < n - 1 &&
                nums[i - 1] % 2 == nums[i + 1] % 2)
            {
                var mid = nums[i - 1] + (nums[i + 1] - nums[i - 1]) / 2;
                var leftContribution = prefix[i - 1] >= 2 &&
                    nums[i - 2] - nums[i - 1] == nums[i - 1] - mid ?
                        prefix[i - 1] : 1;

                var rightContribution = suffix[i + 1] >= 2 &&
                    nums[i + 2] - nums[i + 1] == nums[i + 1] - mid ?
                        suffix[i + 1] : 1;

                result = Math.Max(result,
                    leftContribution + rightContribution + 1);
            }
        }

        return result;
        
    }
}