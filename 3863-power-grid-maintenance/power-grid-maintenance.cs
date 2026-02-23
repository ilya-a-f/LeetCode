public class Solution
{
    public int[] ProcessQueries(int c, int[][] connections, int[][] queries)
    {
        var result = new List<int>();
        var offline = new HashSet<int>();
        var dict = new Dictionary<int, SortedSet<int>>();
        var roots = Enumerable.Range(0, c + 1).ToArray();
        var sizes = Enumerable.Repeat(1, c + 1).ToArray();

        foreach (var conn in connections)
        {
            Union(conn[0], conn[1]);
        }

        for (var i = 0; i <= c; i++)
        {
            var root = Find(i);
            if (!dict.TryGetValue(root, out var set))
                dict[root] = set = new();
            
            set.Add(i);
        }

        foreach (var query in queries)
        {
            switch (query[0])
            {
                case 1:
                    var root1 = Find(query[1]);
                    if (dict[root1].Contains(query[1]))
                        result.Add(query[1]);
                    else if (dict[root1].Min != 0)
                        result.Add(dict[root1].Min);
                    else
                        result.Add(-1);
                    break;
                
                case 2:
                    var root2 = Find(query[1]);
                    dict[root2].Remove(query[1]);
                    break;
            }
        }

        return result.ToArray();

        int Find(int x)
        {
            if (roots[x] != x)
                roots[x] = Find(roots[x]);
            
            return roots[x];
        }

        void Union(int x1, int x2)
        {
            var root1 = Find(x1);
            var root2 = Find(x2);

            if (root1 == root2)
                return;
            
            if (sizes[root1] < sizes[root2])
                (root1, root2) = (root2, root1);
            
            sizes[root1] += sizes[root2];
            roots[root2] = root1;
        }
    }
}