public class Solution
{
    public int MinMutation(string startGene, string endGene, string[] bank)
    {
        var visited = new HashSet<string>();
        var queue = new Queue<string>();
        var dict = BuildAdjacencyDict();
        queue.Enqueue(startGene);
        visited.Add(startGene);

        for (var mutation = 0; queue.Count > 0; mutation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var gene = queue.Dequeue();

            foreach (var candidate in dict[gene])
            {
                if (candidate == endGene)
                    return mutation + 1;

                if (visited.Add(candidate))
                    queue.Enqueue(candidate);
            }
        }

        return -1;

        Dictionary<string, List<string>> BuildAdjacencyDict()
        {
            var dict = new Dictionary<string, List<string>>();
            dict[startGene] = new();
            dict[endGene] = new();

            foreach (var gene in bank)
            {
                dict[gene] = new();

                if (Difference(startGene, gene) == 1)
                {
                    dict[startGene].Add(gene);
                    dict[gene].Add(startGene);
                }
            }

            for (var i = 0; i < bank.Length - 1; i++)
            for (var j = i + 1; j < bank.Length; j++)
            {
                if (Difference(bank[i], bank[j]) == 1)
                {
                    dict[bank[i]].Add(bank[j]);
                    dict[bank[j]].Add(bank[i]);
                }
            }

            return dict;
        }

        int Difference(string s, string t)
        {
            var diff = 0;

            for (var i = 0; i < s.Length; i++)
                diff += s[i] != t[i] ? 1 : 0;

            return diff;
        }
    }
}