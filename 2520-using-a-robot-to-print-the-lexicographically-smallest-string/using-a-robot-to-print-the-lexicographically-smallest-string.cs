public class Solution
{
    public string RobotWithString(string s)
    {
        const int size = 'z' + 1;
        var right = new int[size];
        var left = new int[size];

        foreach (var c in s)
            right[c] += 1;
        
        var result = new StringBuilder();
        var stack = new Stack<char>();
        var index = 0;

        for (var chr = 'a'; chr <= 'z'; chr++)
        {
            while (stack.TryPeek(out var peek) && peek <= chr)
            {
                var cur = stack.Pop();
                left[cur] -= 1;
                result.Append(cur);
            }
            
            while (right[chr] > 0)
            {
                var cur = s[index++];
                right[cur] -= 1;

                if (cur == chr)
                    result.Append(cur);
                else
                {
                    stack.Push(cur);
                    left[cur] += 1;
                }
            }
        }

        while (stack.TryPop(out var cur))
            result.Append(cur);

        return result.ToString();
    }
}