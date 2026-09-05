public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var ranks = new Dictionary<int, int>();
        foreach (var num in nums.Distinct().Order())
            ranks[num] = ranks.Count;

        var arr1 = new FenwickArray(ranks.Count);
        var arr2 = new FenwickArray(ranks.Count);

        arr1.Add(ranks[nums[0]], nums[0]);
        arr2.Add(ranks[nums[1]], nums[1]);

        for (var i = 2; i < nums.Length; i++)
        {
            var rank = ranks[nums[i]];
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

public class FenwickArray
{
    int[] treeArray;
    List<int> valuesList;

    public FenwickArray(int size)
    {
        this.valuesList = new List<int>();
        this.treeArray = new int[size + 1];
    }

    public void Add(int rank, int val)
    {
        valuesList.Add(val);

        for (var i = rank + 1; i < treeArray.Length; i += i & -i)
            treeArray[i]++;
    }

    public int GreaterCount(int rank)
    {
        var lessOrEqual = 0;

        for (var i = rank + 1; i > 0; i -= i & -i)
            lessOrEqual += treeArray[i];

        return valuesList.Count - lessOrEqual;
    }

    public IReadOnlyList<int> Values => valuesList;

    public int Count => valuesList.Count;
}