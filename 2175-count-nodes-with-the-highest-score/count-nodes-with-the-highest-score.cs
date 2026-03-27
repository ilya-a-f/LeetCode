public class Solution
{
    public int CountHighestScoreNodes(int[] parents)
    {
        var n = parents.Length;
        var result = (count: 0, score: 0L);
        var children = BuildChildrenList();
        var stack = new Stack<(int, bool)>();
        var sizes = new Stack<int>();
        stack.Push((0, false));

        while (stack.TryPop(out var next))
        {
            var (node, visited) = next;
            
            if (!visited && children[node].Count > 0)
            {
                stack.Push((node, true));

                foreach (var child in children[node])
                    stack.Push((child, false));

                continue;
            }

            var size = 1;
            var score = 1L;

            foreach (var child in children[node])
            {
                size += sizes.Peek();
                score *= sizes.Peek();
                sizes.Pop();
            }

            sizes.Push(size);

            if (node != 0)
                score *= n - size;

            if (result.score < score)
                result = (0, score);

            if (result.score == score)
                result.count += 1;
        }

        return result.count;

        List<int>[] BuildChildrenList()
        {
            var children = new List<int>[n];

            for (var i = 0; i < n; i++)
                children[i] = new(2);
            
            for (var i = 1; i < n; i++)
            {
                var parent = parents[i];
                children[parent].Add(i);
            }

            return children;
        }
    }
}