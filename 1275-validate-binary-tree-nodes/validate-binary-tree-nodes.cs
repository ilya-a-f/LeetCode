public class Solution
{
    public bool ValidateBinaryTreeNodes(int n, int[] leftChild, int[] rightChild)
    {
        var uf = new UnionFind(n);

        for (var i = 0; i < n; i++)
        {
            var left = leftChild[i];
            var right = rightChild[i];

            if (left != -1 && !uf.IsRoot(left) ||
                right != -1 && !uf.IsRoot(right))
                return false;
            
            if (left != -1 && !uf.Union(i, left))
                return false;

            if (right != -1 && !uf.Union(i, right))
                return false;
        }

        Console.WriteLine(uf.Components);

        return uf.Components == 1;
    }
}

public class UnionFind(int n)
{
    int[] roots = [..Enumerable.Range(0, n)];
    int[] sizes = [..Enumerable.Repeat(1, n)];
    public int Components { get; private set; } = n;

    public bool IsRoot(int x)
    {
        return roots[x] == x;
    }
  
    public int Find(int x)
    {
        if (roots[x] != x)
            roots[x] = Find(roots[x]);
  
        return roots[x];
    }  
  
    public bool Union(int x1, int x2)
    {
        var root1 = Find(x1);
        var root2 = Find(x2);
  
        if (root1 == root2)
            return false;
  
//        if (sizes[root1] < sizes[root2])
  //          (root1, root2) = (root2, root1);
  
        sizes[root1] += sizes[root2];
        roots[root2] = root1;
        Components -= 1;
        return true;
    }
}