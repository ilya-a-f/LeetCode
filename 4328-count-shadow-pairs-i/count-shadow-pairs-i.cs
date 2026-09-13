public class Solution
{
    public long ShadowPairs(int[] nums)
    {
        var result = 0L;
        var stack = new Stack<int>();
        var dict = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            while (stack.TryPeek(out var peek) && peek > num)
                dict.Remove(stack.Pop());

            dict.TryAdd(num, 0);
            result += stack.Count - dict[num];
            stack.Push(num);
            dict[num]++;
        }

        return result;
    }
}