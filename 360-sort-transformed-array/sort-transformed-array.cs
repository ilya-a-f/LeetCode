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
            var valL = Transform(nums[left]);
            var valR = Transform(nums[right]);

            if (a >  0 && valL > valR ||
                a <= 0 && valL < valR)
            {
                result[index] = valL;
                index += step;
                left += 1;
            }
            else
            {
                result[index] = valR;
                index += step;
                right -= 1;
            }
        }

        return result;

        int Transform(int num) => a * num * num + b * num + c;
    }
}