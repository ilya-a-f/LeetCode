public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var ranks = new Dictionary<int, int>();
        foreach (var num in nums.Distinct().Order())
            ranks[num] = ranks.Count;

        var arr1 = new SpecialArray(ranks);
        var arr2 = new SpecialArray(ranks);

        arr1.AddToArray(nums[0]);
        arr2.AddToArray(nums[1]);

        for (var i = 2; i < nums.Length; i++)
        {
            var gc1 = arr1.GreaterCount(nums[i]);
            var gc2 = arr2.GreaterCount(nums[i]);

            if (gc1 > gc2 || gc1 == gc2 && arr1.Count <= arr2.Count)
                arr1.AddToArray(nums[i]);
            else
                arr2.AddToArray(nums[i]);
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

    public int GreaterCount(int val)
    {
        var lessOrEqual = Query(ranks[val]);
        return valuesList.Count - lessOrEqual;
    }

    public void AddToArray(int val)
    {
        valuesList.Add(val);
        Update(ranks[val], +1);
    }

    public IEnumerator<int> GetEnumerator() => valuesList.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public int Count => valuesList.Count;

    void Update(int index, int delta)
    {
        for (var i = ++index; i < treeArray.Length; i += i & -i)
            treeArray[i] += delta;
    }

    int Query(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArray[i];

        return sum;
    }
}