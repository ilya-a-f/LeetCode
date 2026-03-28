public class Solution
{
    public int MinAbsoluteDifference(int[] nums)
    {
        var prev1  = null as int?;
        var prev2  = null as int?;
        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            switch (nums[i])
            {
                case 1:
                    if (prev2 is int p2)
                        result = Math.Min(result, i - p2);

                    prev1 = i;
                    break;

                case 2:
                    if (prev1 is int p1)
                        result = Math.Min(result, i - p1);

                    prev2 = i;
                    break;
            }
        }

        return result == int.MaxValue ? -1 : result;
    }
}