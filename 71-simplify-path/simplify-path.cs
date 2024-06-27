using static System.StringSplitOptions;

public class Solution
{
    public string SimplifyPath(string path)
    {
        var dirs = path.Split('/', RemoveEmptyEntries);
        var stack = new Stack<string>();

        foreach (var dir in dirs)
        {
            if (dir == "..")
                stack.TryPop(out _);
            else if (dir != ".")
                stack.Push(dir);
        }

        return new StringBuilder()
            .Append('/')
            .AppendJoin('/', stack.Reverse())
            .ToString();
    }
}