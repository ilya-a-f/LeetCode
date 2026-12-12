using System.Text.RegularExpressions;

public class Solution
{
    static Regex regex = new(@"(\d+):(start|end):(\d+)");

    public int[] ExclusiveTime(int n, IList<string> logs)
    {
        var time = 0;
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
                    callStack.Push(functionId);
                    time = timestamp;
                    break;

                case "start" when callStack.Count > 0:
                    var currentId = callStack.Peek();
                    result[currentId] += timestamp - time;
                    callStack.Push(functionId);
                    time = timestamp;
                    break;

                case "end":
                    callStack.Pop();
                    result[functionId] += timestamp - time + 1;
                    time = timestamp + 1;
                    break;
            }
        }

        return result;
    }
}