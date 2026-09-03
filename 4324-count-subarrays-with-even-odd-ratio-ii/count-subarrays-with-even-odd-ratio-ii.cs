public class Solution
{
    public long CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0L;
        var prefix = PrefixSum().Order().ToArray();
        var tree = new FenwickTree(prefix.Length);

        foreach (var sum in PrefixSum())
        {
            var index = prefix.BinarySearch(sum);
            result += tree.Query(index);
            tree.Update(index, +1);
        }

        return result;

        IEnumerable<long> PrefixSum()
        {
            var sum = 0L;
            yield return sum;

            foreach (var num in nums)
            {
                sum += int.IsOddInteger(num) ? +a : -b;
                yield return sum;
            }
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