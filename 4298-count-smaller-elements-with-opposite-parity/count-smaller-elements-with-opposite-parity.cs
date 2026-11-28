public class Solution
{
    public int[] CountSmallerOppositeParity(int[] nums)
    {
        var n = nums.Length;
        var answer = new int[n];
        var maxValue = nums.Max();
        var oddTree = new FenwickTree(maxValue);
        var evnTree = new FenwickTree(maxValue);

        for (var i = n - 1; i >= 0; i--)
        {
            var altTree = int.IsOddInteger(nums[i]) ? evnTree : oddTree;
            var dirTree = int.IsOddInteger(nums[i]) ? oddTree : evnTree;
            answer[i] = altTree.Query(nums[i] - 1);
            dirTree.Insert(nums[i]);
        }

        return answer;
    }
}

public class FenwickTree
{
    int maxValue;

    Dictionary<int, int> tree = new();

    public FenwickTree(int maxValue) => this.maxValue = maxValue;

    public void Insert(int value)
    {
        for (value++; value <= maxValue + 1; value += value & -value)
            tree[value] = tree.GetValueOrDefault(value) + 1;
    }

    public int Query(int value)
    {
        var sum = 0;

        for (value++; value > 0; value -= value & -value)
            sum += tree.GetValueOrDefault(value);

        return sum;
    }
}