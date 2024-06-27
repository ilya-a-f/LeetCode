using static System.StringSplitOptions;

public class Solution
{
    public string SimplifyPath(string path)
    {
        var stack = new Stack<string>();
        var dirs = path.Split('/', RemoveEmptyEntries);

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