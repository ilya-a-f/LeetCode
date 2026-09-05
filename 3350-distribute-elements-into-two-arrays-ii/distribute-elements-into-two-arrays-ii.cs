public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var values = nums.Distinct().Order().ToList();
        var arr1 = new SpecialArray(values) { nums[0] };
        var arr2 = new SpecialArray(values) { nums[1] };

        for (var i = 2; i < nums.Length; i++)
        {
            var gc1 = arr1.GreaterCount(nums[i]);
            var gc2 = arr2.GreaterCount(nums[i]);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
                arr1.Add(nums[i]);
            else
                arr2.Add(nums[i]);
        }

        return arr1.Concat(arr2).ToArray();
    }
}

public class SpecialArray : IEnumerable<int>
{
    int[] tree;
    List<int> values;
    List<int> domain;

    public SpecialArray(List<int> domain)
    {
        this.domain = domain;
        this.values = new List<int>();
        this.tree = new int[domain.Count + 1];
    }

    public void Add(int val)
    {
        values.Add(val);
        var index = domain.BinarySearch(val);

        for (var i = index + 1; i < tree.Length; i += i & -i)
            tree[i]++;
    }

    public int GreaterCount(int val)
    {
        var lessOrEqual = 0;
        var index = domain.BinarySearch(val);

        for (var i = index + 1; i > 0; i -= i & -i)
            lessOrEqual += tree[i];

        return values.Count - lessOrEqual;
    }

    public int Count => values.Count;

    public IEnumerator<int> GetEnumerator() => values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => values.GetEnumerator();
}