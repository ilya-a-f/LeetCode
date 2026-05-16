public class Solution
{
    public bool SequenceReconstruction(int[] nums, IList<IList<int>> sequences)
    {
        var n = nums.Length;
        var queue = new Queue<int>();
        var (adj, indegree) = ProcessSequences(n, sequences);

        for (var i = 1; i <= n; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        while (queue.Count == 1)
        {
            var curr = queue.Dequeue();

            foreach (var next in adj[curr])
            {
                if (--indegree[next] == 0)
                    queue.Enqueue(next);
            }
        }

        return queue.Count == 0;

        static (List<int>[] Adjacency, int[] Indegree) ProcessSequences(
            int n, IList<IList<int>> sequences)
        {
            var adj = new List<int>[n + 1];
            var indegree = new int[n + 1];

            for (var i = 1; i <= n; i++)
                adj[i] = new List<int>();

            foreach (var sequence in sequences)
            {
                for (var i = 1; i < sequence.Count; i++)
                {
                    var prev = sequence[i - 1];
                    var next = sequence[i];

                    if (!adj[prev].Contains(next))
                        adj[prev].Add(next);

                    indegree[next]++;
                }
            }

            return (adj, indegree);
        }
    }
}