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
                    if (i - prev2 < result)
                        result = i - prev2.Value;

                    prev1 = i;
                    break;
                
                case 2:
                    if (i - prev1 < result)
                        result = i - prev1.Value;

                    prev2 = i;
                    break;
            }
        }
        
        return result == int.MaxValue ? -1 : result;
    }
}