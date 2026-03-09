public class Solution
{
    public bool IsPreorder(IList<IList<int>> nodes)
    {
        var stack = new Stack<int>([-1]);

        foreach (var node in nodes)
        {
            var id = node[0];
            var parentId = node[1];

            while (stack.TryPeek(out var peek)
                && peek != parentId)
                stack.Pop();

            if (stack.Count == 0)
                return false;

            stack.Push(id);
        }

        return true;
    }
}