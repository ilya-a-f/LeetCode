public class Solution
{
    public int CountHighestScoreNodes(int[] parents)
    {
        var result = 0;
        var maxScore = 0L;
        var n = parents.Length;
        var lookup = Enumerable.Range(0, n).ToLookup(i => parents[i]);
        var stack = new Stack<(int, bool)>();
        var sizes = new int[n];
        stack.Push((0, false));

        while (stack.TryPop(out var next))
        {
            switch (next)            
            {
                case (var node, true):
                    var score = 1L;
                    sizes[node] = 1;

                    foreach (var child in lookup[node])
                    {
                        sizes[node] += sizes[child];
                        score *= sizes[child];
                    }

                    if (node != 0)
                        score *= n - sizes[node];

                    if (maxScore < score)
                    {
                        maxScore = score;
                        result = 0;
                    }

                    if (maxScore == score)
                        result += 1;
                    
                    break;
                
                case (var node, false):
                    stack.Push((node, true));
                    foreach (var child in lookup[node])
                        stack.Push((child, false));
                    break;
            }
        }

        return result;
    }
}