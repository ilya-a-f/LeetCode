public class Solution
{
    public IList<int> CountOfPeaks(int[] nums, int[][] queries)
    {
        var n = nums.Length;
        var result = new List<int>();
        var tree = new FenwickTree(n);

        for (var i = 0; i < n; i++)
            tree.Update(i, IsPeak(i));

        foreach (var q in queries)
        {
            switch (q[0], q[1], q[2])
            {
                case (1, var l, var r) when l < r - 1:
                    var sumR = tree.PrefixSum(r - 1);
                    var sumL = tree.PrefixSum(l);
                    result.Add(sumR - sumL);
                    break;

                case (1, var l, var r):
                    result.Add(0);
                    break;

                case (2, var index, var val):
                    var peakL = IsPeak(index - 1);
                    var peakM = IsPeak(index + 0);
                    var peakR = IsPeak(index + 1);

                    nums[index] = val;

                    tree.Update(index - 1, IsPeak(index - 1) - peakL);
                    tree.Update(index + 0, IsPeak(index + 0) - peakM);
                    tree.Update(index + 1, IsPeak(index + 1) - peakR);
                    break;
            }
        }

        return result;

        int IsPeak(int index) => 
            index > 0 && index + 1 < n &&
            nums[index] > nums[index - 1] &&
            nums[index] > nums[index + 1] ? 1 : 0;
    }
}

public class FenwickTree
{
    int size;
    int[] treeArray;

    public FenwickTree(int size)
    {
        this.size = size;
        this.treeArray = new int[size + 1];
    }

    public void Update(int index, int delta)
    {
        if (index < 0 || index >= size || delta == 0)
            return;

        for (var i = ++index; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    public int PrefixSum(int index)
    {
        var sum = 0;

        if (index < 0 || index >= size)
            return sum;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}