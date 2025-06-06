public class Solution
{
    public string RobotWithString(string s)
    {        
        var idx = 0;
        var freq = new int['z' + 1];
        var stack = new Stack<char>();
        var result = new StringBuilder(s.Length);

        foreach (var c in s)
            freq[c] += 1;

        for (var chr = 'a'; chr <= 'z'; chr++)
        {
            if (freq[chr] == 0)
                continue;

            while (stack.TryPeek(out var peek) && peek <= chr)
                result.Append(stack.Pop());

            while (freq[chr] > 0)
            {
                var c = s[idx];
                freq[c] -= 1;
                idx += 1;

                if (c == chr)
                    result.Append(c);
                else
                    stack.Push(c);
            }
        }

        while (stack.TryPop(out var pop))
            result.Append(pop);

        return result.ToString();
    }
}