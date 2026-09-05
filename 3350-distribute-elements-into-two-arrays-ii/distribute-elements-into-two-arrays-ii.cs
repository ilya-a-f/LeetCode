public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var rank = new Dictionary<int, int>();        
        foreach (var num in nums.Distinct().Order())
            rank[num] = rank.Count;

        var tree1 = new FenwickTree(rank.Count);
        var tree2 = new FenwickTree(rank.Count);

        var arr1 = new List<int>() { nums[0] };
        var arr2 = new List<int>() { nums[1] };

        tree1.Update(rank[nums[0]], +1);
        tree2.Update(rank[nums[1]], +1);

        foreach (var num in nums.Skip(2))
        {
            var index = rank[num];
            var gc1 = arr1.Count - tree1.Query(index);
            var gc2 = arr2.Count - tree2.Query(index);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
            {
                tree1.Update(index, +1);
                arr1.Add(num);
            }
            else
            {
                tree2.Update(index, +1);
                arr2.Add(num);
            }
        }

        return arr1.Concat(arr2).ToArray();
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