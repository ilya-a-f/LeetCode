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

        var values1 = arr1.GetValues();
        var values2 = arr2.GetValues();
        return values1.Concat(values2).ToArray();
    }
}

public class SpecialArray
{
    int[] treeArray;
    List<int> valuesList = [];
    IReadOnlyDictionary<int, int> ranks;

    public SpecialArray(IReadOnlyDictionary<int, int> ranks)
    {
        this.ranks = ranks;
        this.treeArray = new int[ranks.Count + 1];
    }

    public IList<int> GetValues() => valuesList;

    public int GreaterCount(int val) =>
        valuesList.Count - Query(ranks[val]);

    public void AddToArray(int val)
    {
        valuesList.Add(val);
        Update(ranks[val], +1);
    }

    public int Count => valuesList.Count;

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