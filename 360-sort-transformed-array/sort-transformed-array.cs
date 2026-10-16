public class Solution
{
    public int[] SortTransformedArray(int[] nums, int a, int b, int c)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = new int[nums.Length];
        var reverse = a > 0 || a == 0 && b < 0;
        var index = reverse ? nums.Length - 1 : 0;
        var delta = reverse ? -1 : +1;

        while (left <= right)
        {
            var valL = Transform(nums[left]);
            var valR = Transform(nums[right]);

            if (reverse && valL > valR ||
                !reverse && valL < valR)
            {
                result[index] = valL;
                index += delta;
                left += 1;
            }
            else
            {
                result[index] = valR;
                index += delta;
                right -= 1;
            }
        }

        return result;

        int Transform(int num) => a * num * num + b * num + c;
    }
}