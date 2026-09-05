public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var ranks = new Dictionary<int, int>();
        foreach (var num in nums.Distinct().Order())
            ranks[num] = ranks.Count;

        var arr1 = new SpecialArray(ranks) { nums[0] };
        var arr2 = new SpecialArray(ranks) { nums[1] };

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
    int[] treeArray;
    List<int> valuesList;
    IReadOnlyDictionary<int, int> ranks;

    public SpecialArray(IReadOnlyDictionary<int, int> ranks)
    {
        this.ranks = ranks;
        this.valuesList = new List<int>();
        this.treeArray = new int[ranks.Count + 1];
    }

    public void Add(int val)
    {
        valuesList.Add(val);

        for (var i = ranks[val] + 1; i < treeArray.Length; i += i & -i)
            treeArray[i]++;
    }

    public int GreaterCount(int val)
    {
        var lessOrEqual = 0;

        for (var i = ranks[val] + 1; i > 0; i -= i & -i)
            lessOrEqual += treeArray[i];

        return valuesList.Count - lessOrEqual;
    }

    public int Count => valuesList.Count;

    public IEnumerator<int> GetEnumerator() => valuesList.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => valuesList.GetEnumerator();
}