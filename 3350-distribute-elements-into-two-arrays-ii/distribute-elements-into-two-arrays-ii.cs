public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var distinct = new SortedSet<int>(nums);
        var rankOf = new Dictionary<int, int>();
        foreach (var num in distinct)
            rankOf[num] = rankOf.Count;

        var arr1 = new SpecialArray(rankOf.Count);
        var arr2 = new SpecialArray(rankOf.Count);

        arr1.Add(rankOf[nums[0]], nums[0]);
        arr2.Add(rankOf[nums[1]], nums[1]);

        for (var i = 2; i < nums.Length; i++)
        {
            var rank = rankOf[nums[i]];
            var gc1 = arr1.GreaterCount(rank);
            var gc2 = arr2.GreaterCount(rank);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
                arr1.Add(rank, nums[i]);
            else
                arr2.Add(rank, nums[i]);
        }

        return arr1.Values.Concat(arr2.Values).ToArray();
    }
}

public class SpecialArray
{
    readonly int[] tree;
    readonly List<int> values;

    public SpecialArray(int size)
    {
        this.tree = new int[size + 1];
        this.values = new List<int>();
    }

    public void Add(int rank, int val)
    {
        values.Add(val);

        for (var i = rank + 1; i < tree.Length; i += i & -i)
            tree[i]++;
    }

    public int GreaterCount(int rank)
    {
        var lessOrEqual = 0;

        for (var i = rank + 1; i > 0; i -= i & -i)
            lessOrEqual += tree[i];

        return values.Count - lessOrEqual;
    }

    public IReadOnlyList<int> Values => values;

    public int Count => values.Count;
}