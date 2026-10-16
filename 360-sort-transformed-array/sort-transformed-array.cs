public class Solution
{
    public int[] SortTransformedArray(int[] nums, int a, int b, int c)
    {
        var left = 0;
        var right = nums.Length - 1;
        var result = new List<int>();
        var reverse = a > 0 || a == 0 && b < 0;

        while (left <= right)
        {
            var valL = Transform(nums[left]);
            var valR = Transform(nums[right]);

            if (!reverse && valL < valR ||
                reverse && valL > valR)
            {
                result.Add(valL);
                left += 1;
            }
            else
            {
                result.Add(valR);
                right -= 1;
            }
        }

        if (reverse)
            result.Reverse();

        return result.ToArray();

        int Transform(int num) => a * num * num + b * num + c;
    }
}