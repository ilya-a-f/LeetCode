public class Solution
{
    public int[] SortTransformedArray(int[] nums, int a, int b, int c)
    {
        var n = nums.Length;
        var result = new int[n];
        var step = a > 0 ? -1 : +1;
        var index = a > 0 ? n - 1 : 0;

        for (int left = 0, right = n - 1; left <= right;)
        {
            var transformedLeft = Transform(nums[left]);
            var transformedRight = Transform(nums[right]);

            if (transformedLeft > transformedRight == a > 0)
            {
                result[index] = transformedLeft;
                index += step;
                left += 1;
            }
            else
            {
                result[index] = transformedRight;
                index += step;
                right -= 1;
            }
        }

        return result;

        int Transform(int num) => a * num * num + b * num + c;
    }
}