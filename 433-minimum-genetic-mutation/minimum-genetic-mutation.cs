public class Solution
{
    public int MinMutation(string startGene, string endGene, string[] bank)
    {
        var visited = new HashSet<string>();
        var queue = new Queue<string>();
        queue.Enqueue(startGene);
        visited.Add(startGene);

        for (var mutation = 0; queue.Count > 0; mutation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var gene = queue.Dequeue();

            foreach (var candidate in bank)
            {
                if (Difference(gene, candidate) != 1)
                    continue;

                if (candidate == endGene)
                    return mutation + 1;

                if (visited.Add(candidate))
                    queue.Enqueue(candidate);
            }
        }

        return -1;

        int Difference(string s, string t)
        {
            var diff = 0;

            for (var i = 0; i < s.Length; i++)
                diff += s[i] != t[i] ? 1 : 0;

            return diff;
        }
    }
}