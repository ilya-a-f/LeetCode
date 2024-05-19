public class Solution
{
    public int[] DailyTemperatures(int[] temperatures)
    {
        var stack = new Stack<int>();
        var answer = new int[temperatures.Length];

        for (var i = 0; i < temperatures.Length; i++)
        {
            while (stack.TryPeek(out var peek) && temperatures[peek] < temperatures[i])
            {
                var prev = stack.Pop();
                answer[prev] = i - prev;
            }

            stack.Push(i);
        }

        return answer;
    }
}