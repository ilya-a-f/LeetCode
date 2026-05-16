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

        (int[][] Adjacency, int[] Indegree, int Count) ProcessSequences()
        {
            var n = nums.Length;
            var arr = new int[n + 1][];
            var outdegree = new int[n + 1];
            var indegree = new int[n + 1];
            var set = new HashSet<int>();

            foreach (var sequence in sequences)
            {
                set.Add(sequence[0]);

                for (var i = 1; i < sequence.Count; i++)
                {
                    var prev = sequence[i - 1];
                    var next = sequence[i];
                    outdegree[prev]++;
                    indegree[next]++;
                    set.Add(next);
                }
            }

            for (var i = 1; i <= n; i++)
            {
                var size = outdegree[i];
                arr[i] = new int[size];
            }

            Array.Clear(outdegree);

            foreach (var sequence in sequences)
            {
                for (var i = 1; i < sequence.Count; i++)
                {
                    var prev = sequence[i - 1];
                    var next = sequence[i];
                    var index = outdegree[prev]++;
                    arr[prev][index] = next;
                }
            }

            return (arr, indegree, set.Count);
        }
    }
}