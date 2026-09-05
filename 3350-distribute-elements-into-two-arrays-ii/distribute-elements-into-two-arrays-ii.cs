public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var ranks = new Dictionary<int, int>();
        foreach (var num in nums.Distinct().Order())
            ranks[num] = ranks.Count;

        var tree1 = new FenwickTree(ranks.Count);
        var arr1 = new List<int>() { nums[0] };
        tree1.Update(ranks[nums[0]], +1);

        var tree2 = new FenwickTree(ranks.Count);
        var arr2 = new List<int>() { nums[1] };
        tree2.Update(ranks[nums[1]], +1);

        for (var i = 2; i < nums.Length; i++)
        {
            var rank = ranks[nums[i]];
            var gc1 = arr1.Count - tree1.Query(rank);
            var gc2 = arr2.Count - tree2.Query(rank);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
            {
                arr1.Add(nums[i]);
                tree1.Update(rank, +1);
            }
            else
            {
                arr2.Add(nums[i]);
                tree2.Update(rank, +1);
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