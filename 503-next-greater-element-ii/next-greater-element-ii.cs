public class Solution
{
    public int[] NextGreaterElements(int[] nums)
    {
        var n = nums.Length;
        var stack = new Stack<int>();
        var result = new int[nums.Length];
        Array.Fill(result, -1);

        for (var i = 0; i < nums.Length * 2; i++)
        {
            var curr = i % n;

            while (stack.TryPeek(out var peek) && nums[peek] < nums[curr])
            {
                var prev = stack.Pop();
                result[prev] = nums[curr];
            }

            stack.Push(curr);
        }

        return result;
    }
}