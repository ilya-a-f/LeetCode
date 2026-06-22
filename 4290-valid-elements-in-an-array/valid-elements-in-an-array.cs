public class Solution
{
    public IList<int> FindValidElements(int[] nums)
    {
        var counter = 0;
        var max = nums.Max();
        var left = nums.IndexOf(max);
        var right = nums.LastIndexOf(max);
        var leftMax = int.MinValue;
        var rightMax = int.MinValue;

        for (var i = 0; i <= left; i++)
        {
            if (leftMax < nums[i])
            {
                leftMax = nums[i];
                counter += 1;
            }
        }

        for (var i = nums.Length -1 ; i >= right; i--)
        {
            if (rightMax < nums[i])
            {
                rightMax = nums[i];
                counter += 1;
            }
        }

        counter -= left == right ? 1 : 0;
        var result = new int[counter];
        leftMax = int.MinValue;
        rightMax = int.MinValue;
        counter = 0;

        for (var i = 0; i <= left; i++)
        {
            if (leftMax < nums[i])
            {
                leftMax = nums[i];
                result[counter++] = nums[i];
            }
        }


        counter = 1;

        for (var i = nums.Length - 1; i >= right; i--)
        {
            if (rightMax < nums[i])
            {
                rightMax = nums[i];
                result[^counter++] = nums[i];
            }
        }

        return result;
    }
}