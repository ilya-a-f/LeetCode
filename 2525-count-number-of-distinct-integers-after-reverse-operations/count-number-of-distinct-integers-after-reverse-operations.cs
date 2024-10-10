public class Solution
{
    public int CountDistinctIntegers(int[] nums) =>
        nums.Select(Reverse).Concat(nums).ToHashSet().Count();

    private int Reverse(int num)
    {
        var rev = 0;

        for (var i = num; i > 0; i /= 10)
            rev = rev * 10 + i % 10;

        return rev;
    }
}