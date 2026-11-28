public class Solution
{
    public int[] CountSmallerOppositeParity(int[] nums)
    {
        var n = nums.Length;
        var answer = new int[n];
        var oddTree = new BinaryIndexedTree(n);
        var evnTree = new BinaryIndexedTree(n);
        var sortedValues = nums.Order().ToArray();

        for (var i = n - 1; i >= 0; i--)
        {
            var isOddInteger = int.IsOddInteger(nums[i]);
            var sameParityTree = isOddInteger ? oddTree : evnTree;
            var diffParityTree = isOddInteger ? evnTree : oddTree;
            var index = sortedValues.BinarySearch(nums[i]);
            answer[i] = diffParityTree.Query(index - 1);
            sameParityTree.Update(index, +1);
        }

        return answer;
    }
}

public class BinaryIndexedTree
{
    int[] tree;

    public BinaryIndexedTree(int size) => tree = new int[size + 1];

    public void Update(int index, int delta)
    {
        for (var i = ++index; i < tree.Length; i += i & -i)
            tree[i] += delta;
    }

    public int Query(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += tree[i];

        return sum;
    }
}