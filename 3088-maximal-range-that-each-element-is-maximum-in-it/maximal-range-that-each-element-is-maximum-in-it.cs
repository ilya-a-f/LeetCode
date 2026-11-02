using Item = (int Num, int Index);

public class Solution
{
    public int[] MaximumLengthOfRanges(int[] nums)
    {
        var n = nums.Length;
        var result = new int[n];
        var stack = new Stack<Item>();
        stack.Push((int.MaxValue, -1));

        for (var i = 0; i < n; i++)
        {
            while (stack.Peek().Num < nums[i])
                result[stack.Pop().Index] += i;

            result[i] -= stack.Peek().Index + 1;
            stack.Push((nums[i], i));
        }

        while (stack.Count > 1)
            result[stack.Pop().Index] += n;

        return result;
    }
}