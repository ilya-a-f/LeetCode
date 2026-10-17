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
            var transLeft  = Transform(nums[left ], a, b, c);
            var transRight = Transform(nums[right], a, b, c);

            if (transLeft > transRight == a > 0)
            {
                result[index] = transLeft;
                index += step;
                left += 1;
            }
            else
            {
                result[index] = transRight;
                index += step;
                right -= 1;
            }
        }

        return result;

        static int Transform(int num, int a, int b, int c) =>
            a * num * num + b * num + c;
    }
}