public class Solution
{
    public int[] LexicographicallySmallestArray(int[] nums, int limit)
    {
        var n = nums.Length;
        var result = new int[n];
        var uf = new UnionFind(n);
        var dict = new Dictionary<int, List<int>>();
        var indices = Enumerable.Range(0, n).ToArray();
        Array.Sort(nums, indices);

        for (var i = 1; i < n; i++)
        {
            if (nums[i] - nums[i - 1] <= limit)
                uf.Union(indices[i], indices[i - 1]);
        }

        for (var i = n - 1; i >= 0; i--)
        {
            var index = indices[i];
            var root = uf.Find(index);

            if (!dict.TryGetValue(root, out var list))
                dict[root] = list = new();

            list.Add(nums[i]);
        }

        for (var i = 0; i < n; i++)
        {
            var root = uf.Find(i);
            var list = dict[root];
            result[i] = list[^1];
            list.RemoveAt(list.Count - 1);
        }

        return result;
    }
}

public class UnionFind
{
    private int[] roots;
    private int[] sizes;

    public UnionFind(int n)
    {
        roots = new int[n];
        sizes = new int[n];

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
        }
    }

    public int Find(int x)
    {
        if (roots[x] != x)
            roots[x] = Find(roots[x]);

        return roots[x];
    }

    public void Union(int x1, int x2)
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