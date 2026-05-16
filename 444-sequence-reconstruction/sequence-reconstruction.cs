public class Solution
{
    public bool SequenceReconstruction(int[] nums, IList<IList<int>> sequences)
    {
        var (adj, indegree, count) = ProcessSequences();
        
        var queue = new Queue<int>();

        for (var i = 1; i <= nums.Length; i++)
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

        (List<int>[] Adjacency, int[] Indegree, int Count) ProcessSequences()
        {
            var count = 0;
            var n = nums.Length;
            var counter = new int[n + 1];
            var indegree = new int[n + 1];
            var arr = new List<int>[n + 1];

            for (var i = 1; i <= n; i++)
            {
                arr[i] = new List<int>();
            }

            foreach (var sequence in sequences)
            {
                if (counter[sequence[0]]++ == 0)
                    count++;

                for (var i = 1; i < sequence.Count; i++)
                {
                    var prev = sequence[i - 1];
                    var next = sequence[i];
                    indegree[next]++;

                    if (!arr[prev].Contains(next))                        
                        arr[prev].Add(next);

                    if (counter[next]++ == 0)
                        count++;
                }
            }

            return (arr, indegree, count);
        }
    }
}