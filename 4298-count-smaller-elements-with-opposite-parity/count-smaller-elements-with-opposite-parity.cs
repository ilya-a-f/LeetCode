public class Solution
{
    public int[] CountSmallerOppositeParity(int[] nums)
    {
        var n = nums.Length;
        var answer = new int[n];
        var ordered = nums.Order().ToArray();
        var oddTree = new BinaryIndexedTree(n);
        var evnTree = new BinaryIndexedTree(n);

        for (var i = n - 1; i >= 0; i--)
        {
            var isOddParity = int.IsOddInteger(nums[i]);
            var sameParityTree = isOddParity ? oddTree : evnTree;
            var diffParityTree = isOddParity ? evnTree : oddTree;
            var index = Array.BinarySearch(ordered, nums[i]);
            answer[i] = diffParityTree.PrefixSum(index);
            sameParityTree.Increment(index);
        }

        return answer;
    }
}

public class BinaryIndexedTree
{
    int[] tree;

    public BinaryIndexedTree(int size) => tree = new int[size + 1];

    public void Increment(int index)
    {
        for (var i = ++index; i < tree.Length; i += i & -i)
            tree[i] += 1;
    }

    public int PrefixSum(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += tree[i];

        return sum;
    }
}