public class Solution
{
    public int[] CountSmallerOppositeParity(int[] nums)
    {
        var n = nums.Length;
        var answer = new int[n];
        var sorted = nums.Distinct().Order().ToList();
        var oddTree = new FenwickTree(sorted.Count);
        var evnTree = new FenwickTree(sorted.Count);

        for (var i = n - 1; i >= 0; i--)
        {
            var altTree = int.IsOddInteger(nums[i]) ? evnTree : oddTree;
            var dirTree = int.IsOddInteger(nums[i]) ? oddTree : evnTree;
            var rank = sorted.BinarySearch(nums[i]);
            answer[i] = altTree.Query(rank - 1);
            dirTree.Insert(rank);
        }

        return answer;
    }
}

public class FenwickTree
{
    int size;

    int[] tree;

    public FenwickTree(int size)
    {
        this.size = size;
        tree = new int[size + 1];
    }

    public void Insert(int value)
    {
        for (value++; value <= size; value += value & -value)
            tree[value]++;
    }

    public int Query(int value)
    {
        var sum = 0;

        for (value++; value > 0; value -= value & -value)
            sum += tree[value];

        return sum;
    }
}
