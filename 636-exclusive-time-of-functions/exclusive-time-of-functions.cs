using System.Text.RegularExpressions;
using System.Diagnostics;

public class Solution
{
    static Regex regex = new(@"(\d+):(start|end):(\d+)");

    public int[] ExclusiveTime(int n, IList<string> logs)
    {
        var now = 0;
        var result = new int[n];
        var callStack = new Stack<int>();

        foreach (var log in logs)
        {
            var match = regex.Match(log);
            var functionId = int.Parse(match.Groups[1].Value);
            var startOrEnd = match.Groups[2].Value;
            var timestamp  = int.Parse(match.Groups[3].Value);

            switch (startOrEnd)
            {
                case "start" when callStack.Count == 0:
                {
                    callStack.Push(functionId);
                    now = timestamp;
                    break;
                }

                case "start" when callStack.Count != 0:
                {
                    var currentId = callStack.Peek();
                    result[currentId] += timestamp - now;
                    callStack.Push(functionId);
                    now = timestamp;
                    break;
                }

                case "end":
                {
                    var currentId = callStack.Pop();
                    Debug.Assert(currentId == functionId);
                    result[currentId] += timestamp - now + 1;
                    now = timestamp + 1;
                    break;
                }
            }
        }

        return result;
    }
}