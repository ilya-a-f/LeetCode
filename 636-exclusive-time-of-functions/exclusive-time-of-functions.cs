using System.Text.RegularExpressions;

public class Solution
{
    static Regex regex = new(@"(\d+):(start|end):(\d+)");

    public int[] ExclusiveTime(int n, IList<string> logs)
    {
        var result = new int[n];
        var prevTimestamp = 0;
        var callStack = new Stack<int>();

        foreach (var log in logs)
        {
            var match = regex.Match(log);
            var functionId = int.Parse(match.Groups[1].Value);
            var startOrEnd = match.Groups[2].Value;
            var timestamp = int.Parse(match.Groups[3].Value);

            switch (startOrEnd)
            {
                case "start":
                    if (callStack.TryPeek(out var peek))
                        result[peek] += timestamp - prevTimestamp;

                    callStack.Push(functionId);
                    break;

                case "end":
                    callStack.Pop();
                    timestamp += 1;
                    result[functionId] += timestamp - prevTimestamp;
                    break;
            }

            prevTimestamp = timestamp;
        }

        return result;
    }
}