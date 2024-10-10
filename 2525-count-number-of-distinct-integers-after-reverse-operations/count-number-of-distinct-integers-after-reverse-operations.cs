public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var distinct = new HashSet<int>();
        distinct.UnionWith(nums);
        distinct.UnionWith(nums.Select(Reverse));
        return distinct.Count;
    }

    private int Reverse(int num)
    {
        var rev = 0;

        for (var i = num; i > 0; i /= 10)
            rev = rev * 10 + i % 10;

        return rev;
    }
}