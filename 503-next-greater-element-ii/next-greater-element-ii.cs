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
            while (stack.TryPeek(out var peek) && nums[peek] < nums[i % n])
            {
                var j = stack.Pop();
                result[j] = nums[i % n];
            }

            stack.Push(i % n);
        }
        
        return result;
    }
}