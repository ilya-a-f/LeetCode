public class Solution
{
    public bool SequenceReconstruction(int[] nums, IList<IList<int>> sequences)
    {
        var n = nums.Length;
        var (adj, indegree, count) = ProcessSequences();
        if (count != n)
            return false;
        
        var queue = new Queue<int>();

        for (var i = 1; i <= n; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        if (queue.Count > 1)
            return false;

        while (queue.TryDequeue(out var curr))
        {
            foreach (var next in adj[curr])
            {
                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }

            if (queue.Count > 1)
                return false;
        }

        return true;

        (List<int>[], int[], int) ProcessSequences()
        {
            var arr = new List<int>[n + 1];
            var indegree = new int[n + 1];
            var set = new HashSet<int>();

            for (var i = 1; i <= n; i++)
                arr[i] = new List<int>();

            foreach (var sequence in sequences)
            {
                for (var i = 0; i < sequence.Count; i++)
                {
                    set.Add(sequence[i]);

                    if (i > 0)
                    {
                        var prev = sequence[i - 1];
                        var next = sequence[i];
                        arr[prev].Add(next);
                        indegree[next]++;
                    }
                }
            }

            return (arr, indegree, set.Count);
        }
    }
}