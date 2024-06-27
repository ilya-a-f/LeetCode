public class Solution
{
    public string SimplifyPath(string path)
    {
        var stack = new Stack<string>();

        foreach (var dir in path.Split('/'))
        {
            if (dir == "..")
                stack.TryPop(out _);
            else if (dir != "." && dir != "/" && dir != "")
                stack.Push(dir);
        }

        return new StringBuilder()
            .Append('/')
            .AppendJoin('/', stack.Reverse())
            .ToString();
    }
}