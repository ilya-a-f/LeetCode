public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var rankOf = nums.Distinct().Order().ToArray();
        var arr1 = new SpecialArray(rankOf);
        var arr2 = new SpecialArray(rankOf);

        arr1.Add(nums[0]);
        arr2.Add(nums[1]);

        for (var i = 2; i < nums.Length; i++)
        {
            var gc1 = arr1.GreaterCount(nums[i]);
            var gc2 = arr2.GreaterCount(nums[i]);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
                arr1.Add(nums[i]);
            else
                arr2.Add(nums[i]);
        }

        return arr1.Values.Concat(arr2.Values).ToArray();
    }
}

public class SpecialArray
{
    readonly int[] ranks;
    readonly int[] tree;
    readonly List<int> values;

    public SpecialArray(int[] ranks)
    {
        this.ranks = ranks;
        this.tree = new int[ranks.Length + 1];
        this.values = new List<int>();
    }

    public void Add(int val)
    {
        values.Add(val);
        var rank = ranks.BinarySearch(val);

        for (var i = rank + 1; i < tree.Length; i += i & -i)
            tree[i]++;
    }

    public int GreaterCount(int val)
    {
        var lessOrEqual = 0;
        var rank = ranks.BinarySearch(val);

        for (var i = rank + 1; i > 0; i -= i & -i)
            lessOrEqual += tree[i];

        return values.Count - lessOrEqual;
    }

    public IReadOnlyList<int> Values => values;

    public int Count => values.Count;
}