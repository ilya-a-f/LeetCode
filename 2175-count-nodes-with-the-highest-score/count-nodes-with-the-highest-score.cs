public class Solution
{
    const int Root = 0;

    public int CountHighestScoreNodes(int[] parents)
    {
        var n = parents.Length;
        var result = (Count: 0, Score: 0L);
        var children = BuildChildrenList();
        var stack = new Stack<(int, bool)>();
        var sizes = new Stack<int>();
        stack.Push((Root, false));

        while (stack.TryPop(out var next))
        {
            var (node, visited) = next;

            if (!visited)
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
                var childSize = sizes.Pop();
                score *= childSize;
                size += childSize;
            }

            sizes.Push(size);

            if (node != Root)
                score *= n - size;

            if (result.Score < score)
                result = (0, score);

            if (result.Score == score)
                result.Count += 1;
        }

        return result.Count;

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