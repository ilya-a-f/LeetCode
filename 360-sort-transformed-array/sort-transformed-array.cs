public class Solution
{
    public int[] SortTransformedArray(int[] nums, int a, int b, int c)
    {
        var result = new List<int>();
        var needReverse = a < 0 || a == 0 && b < 0;

        if (a != 0)
        {
            var v = (-1 * b) / (2 * a);
            var index = Array.FindIndex(nums, x => x >= v);
            var right = index == -1 ? nums.Length : index;
            var left = right > 0 ? right - 1 : -1;

            var i = 0;

            while (left >= 0 && right < nums.Length)
            {
                if (!needReverse && Transform(nums[left]) < Transform(nums[right]) ||
                    needReverse && Transform(nums[left]) > Transform(nums[right]))
                    result.Add(Transform(nums[left--]));
                else
                    result.Add(Transform(nums[right++]));
            }

            while (left >= 0)
                result.Add(Transform(nums[left--]));

            while (right < nums.Length)
                result.Add(Transform(nums[right++]));
        }

        if (a == 0)
        {
            for (var i = 0; i < nums.Length; i++)
                result.Add(Transform(nums[i]));
        }

        if (needReverse)
            result.Reverse();

        return result.ToArray();

        int Transform(int num) =>
            a * num * num + b * num + c;
    }
}