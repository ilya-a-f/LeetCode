public class Solution
{
    public string SimplifyPath(string path)
    {
        var stack = new Stack<string>();

        foreach (var dir in path.Split('/'))
        {
            switch (dir)
            {
                case "..":
                    stack.TryPop(out _);
                    break;

                case "." or "/" or "":
                    break;
                
                default:
                    stack.Push(dir);
                    break;
            }

            //Console.WriteLine(string.Join(":", stack));
        }

        return $"/{string.Join('/', stack.Reverse())}";
    }
}