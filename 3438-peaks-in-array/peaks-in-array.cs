public class Solution
{
    public IList<int> CountOfPeaks(int[] nums, int[][] queries)
    {
        var n = nums.Length;
        var result = new List<int>();
        var tree = new FenwickTree(n);

        for (var i = 0; i < n; i++)
        {
            tree.Update(i, IsPeak(i));
        }

        foreach (var query in queries)
        {
            switch (query[0], query[1], query[2])
            {
                case (1, var l, var r) when r - l + 1 >= 3:
                    var sumR = tree.PrefixSum(r - 1);
                    var sumL = tree.PrefixSum(l);
                    result.Add(sumR - sumL);
                    break;

                case (1, var l, var r):
                    result.Add(0);
                    break;

                case (2, var index, var val):
                    tree.Update(index - 1, -IsPeak(index - 1));
                    tree.Update(index    , -IsPeak(index    ));
                    tree.Update(index + 1, -IsPeak(index + 1));

                    nums[index] = val;

                    tree.Update(index - 1, +IsPeak(index - 1));
                    tree.Update(index    , +IsPeak(index    ));
                    tree.Update(index + 1, +IsPeak(index + 1));
                    break;
            }
        }

        return result;

        int IsPeak(int index) => 
            index - 1 >= 0 && index + 1 < n &&
            nums[index] > nums[index - 1] &&
            nums[index] > nums[index + 1] ? 1 : 0;
    }
}

public class FenwickTree
{
    public int[] treeArray;

    public FenwickTree(int n)
    {
        this.treeArray = new int[n + 1];
    }

    public void Update(int index, int delta)
    {
        if (delta == 0 || index < 0 || index + 1 >= treeArray.Length)
            return;

        for (var i = ++index; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    public int PrefixSum(int index)
    {
        if (index < 0 || index + 1 >= treeArray.Length)
            return 0;

        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}