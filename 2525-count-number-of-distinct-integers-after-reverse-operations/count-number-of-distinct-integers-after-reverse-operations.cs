public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var distinct = nums.ToHashSet();

        foreach (var num in nums)
        {
            var rev = 0;

            for (var i = num; i > 0; i /= 10)
                rev = rev * 10 + i % 10;

            distinct.Add(rev);
        }

        return distinct.Count;
    }
}