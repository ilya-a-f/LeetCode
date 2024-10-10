public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var distinct = nums.ToHashSet();

        foreach (var num in nums)
        {
            var rev = 0;

            for (var n = num; n != 0; n /= 10)
                rev = rev * 10 + n % 10;

            distinct.Add(rev);
        }

        return distinct.Count;
    }
}