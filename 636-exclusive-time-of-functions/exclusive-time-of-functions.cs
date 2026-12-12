using System.Text.RegularExpressions;
using System.Diagnostics;

public class Solution
{
    static Regex format = new(@"(\d+):(start|end):(\d+)");

    public int[] ExclusiveTime(int n, IList<string> logs)
    {
        var prev = 0;
        var result = new int[n];
        var callStack = new Stack<int>();

        foreach (var log in logs)
        {
            var match = format.Match(log);
            var eventType = match.Groups[2].Value;
            var timestamp = int.Parse(match.Groups[3].Value);
            var functionId = int.Parse(match.Groups[1].Value);

            switch (eventType)
            {
                case "start" when callStack.Count == 0:
                    callStack.Push(functionId);
                    prev = timestamp;
                    break;

                case "start" when callStack.Count != 0:
                    var runningId = callStack.Peek();
                    result[runningId] += timestamp - prev;
                    callStack.Push(functionId);
                    prev = timestamp;
                    break;

                case "end":
                    var endedId = callStack.Pop();
                    Debug.Assert(endedId == functionId);
                    result[endedId] += timestamp - prev + 1;
                    prev = timestamp + 1;
                    break;
            }
        }

        return result;
    }
}