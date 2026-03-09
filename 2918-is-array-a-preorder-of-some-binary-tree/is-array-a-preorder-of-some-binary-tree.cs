public class Solution
{
    public bool IsPreorder(IList<IList<int>> nodes)
    {
        var stack = new Stack<(int id, int count)>();
        stack.Push((-1, 1));

        foreach (var node in nodes)
        {
            var id = node[0];
            var parentId = node[1];

            while (stack.TryPeek(out var peek) && peek.id != parentId)
                stack.Pop();
            
            if (stack.Count == 0)
                return false;
            
            if (stack.Peek().count == 2)
                return false;
            
            var pop = stack.Pop();
            pop.count += 1;
            stack.Push(pop);
            stack.Push((id, 0));
        }

        return true;
    }
}