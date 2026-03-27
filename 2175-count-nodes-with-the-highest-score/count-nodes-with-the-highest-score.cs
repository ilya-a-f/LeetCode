public class Solution
{
    public int CountHighestScoreNodes(int[] parents)
    {
        var result = 0;
        var maxScore = 0L;
        var n = parents.Length;
        var children = BuildChildrenList();
        var stack = new Stack<(int, bool)>();
        var sizes = new Stack<int>();
        stack.Push((-1, false));

        while (stack.TryPop(out var next))
        {
            var (node, visited) = next;

            if (!visited && children[node + 1].Count > 0)
            {
                stack.Push((node, true));

                foreach (var child in children[node + 1])
                    stack.Push((child, false));

                continue;
            }

            var size = 1;
            var score = 1L;

            foreach (var child in children[node + 1])
            {
                var s = sizes.Pop();
                size += s;
                score *= s;
            }

            if (node != 0)
                score *= n - size;

            if (maxScore < score)
            {
                maxScore = score;
                result = 0;
            }

            if (maxScore == score)
                result += 1;
                    
            sizes.Push(size);
        }

        return result;

        List<int>[] BuildChildrenList()
        {
            var children = new List<int>[n + 1];

            for (var i = 0; i <= n; i++)
                children[i] = new(2);

            for (var i = 0; i < n; i++)
            {
                var parent = parents[i];
                children[parent + 1].Add(i);
            }

            return children;
        }
    }
}