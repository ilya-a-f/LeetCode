public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var distinct = nums.ToHashSet();
        distinct.UnionWith(nums.Select(Reverse));
        return distinct.Count;
    }

    private int Reverse(int num)
    {
        var rev = 0;

        for (var n = num; n > 0; n /= 10)
            rev = rev * 10 + n % 10;

        return rev;
    }
}