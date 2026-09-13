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
            {
                var pop = stack.Pop();
                dict.Remove(pop);
            }

            var equals = dict.GetValueOrDefault(num);
            result += stack.Count - equals;

            dict.TryAdd(num, 0);
            stack.Push(num);
            dict[num] += 1;
        }

        return result;
    }
}