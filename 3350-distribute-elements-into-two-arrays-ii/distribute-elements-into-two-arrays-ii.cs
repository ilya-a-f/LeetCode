public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var n = nums.Length;
        var ranks = new Dictionary<int, int>(n);
        foreach (var num in nums.Order())
            ranks.TryAdd(num, ranks.Count);

        var arr1 = new List<int>();
        var tree1 = new FenwickTree(n);
        AddToArray(arr1, tree1, nums[0]);

        var arr2 = new List<int>();
        var tree2 = new FenwickTree(n);
        AddToArray(arr2, tree2, nums[1]);

        for (var i = 2; i < nums.Length; i++)
        {
            var gc1 = GreaterCount(arr1, tree1, nums[i]);
            var gc2 = GreaterCount(arr2, tree2, nums[i]);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
                AddToArray(arr1, tree1, nums[i]);
            else
                AddToArray(arr2, tree2, nums[i]);
        }

        return arr1.Concat(arr2).ToArray();

        int GreaterCount(IList<int> arr, FenwickTree tree, int val) =>
            arr.Count - tree.Query(ranks[val]);
        
        void AddToArray(IList<int> arr, FenwickTree tree, int val)
        {
            arr.Add(val);
            tree.Update(ranks[val], +1);
        }
    }
}

public class FenwickTree
{
    int[] treeArray;

    public FenwickTree(int size)
    {
        this.treeArray = new int[size + 1];
    }

    public void Update(int index, int delta)
    {
        for (var i = ++index; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    public int Query(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}