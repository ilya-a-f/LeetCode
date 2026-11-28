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
            dirTree.Update(rank, +1);
        }

        return answer;
    }
}

public class FenwickTree
{
    int[] treeArr;

    public FenwickTree(int size) => treeArr = new int[size + 1];

    public void Update(int index, int delta)
    {
        for (var i = ++index; i < treeArr.Length; i += i & -i)
            treeArr[i] += delta;
    }

    public int Query(int index)
    {
        var sum = 0;

        for (var i = ++index; i > 0; i -= i & -i)
            sum += treeArr[i];

        return sum;
    }
}