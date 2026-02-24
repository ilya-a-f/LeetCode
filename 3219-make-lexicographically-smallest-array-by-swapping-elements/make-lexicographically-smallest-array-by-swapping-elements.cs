public class Solution
{
    public int[] LexicographicallySmallestArray(int[] nums, int limit)
    {
        var n = nums.Length;
        var result = new int[n];
        var uf = new UnionFind(n);
        var dict = new Dictionary<int, Stack<int>>();
        var indices = Enumerable.Range(0, n).ToArray();
        Array.Sort(nums, indices);

        //if (uf.Components == 1)
          //  return nums;

        for (var i = 1; i < n; i++)
        {
            if (nums[i] - nums[i - 1] <= limit)
                uf.Union(indices[i], indices[i - 1]);
        }

        for (var i = n - 1; i >= 0; i--)
        {
            var index = indices[i];
            var root = uf.Find(index);

            if (!dict.TryGetValue(root, out var stack))
                dict[root] = stack = new(uf.SizeOf(root));

            stack.Push(nums[i]);
        }

        for (var i = 0; i < n; i++)
        {
            var root = uf.Find(i);
            var stack = dict[root];
            result[i] = stack.Pop();
        }

        return result;
    }
}

public class UnionFind
{
    private int[] roots;
    private int[] sizes;
    
    public int Components { get; private set; }

    public UnionFind(int n)
    {
        Components = n;
        roots = new int[n];
        sizes = new int[n];

        for (var i = 0; i < n; i++)
        {
            roots[i] = i;
            sizes[i] = 1;
        }
    }

    public int SizeOf(int x)
    {
        var root = Find(x);
        return sizes[root];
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
        //Components -= 1;
    }
}