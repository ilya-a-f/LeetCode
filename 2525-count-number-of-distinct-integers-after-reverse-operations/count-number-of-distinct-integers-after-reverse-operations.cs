public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var distinct = nums.ToHashSet();

        foreach (var n in nums)
        {
            var num = 0;

            for (var i = n; i > 0; i /= 10)
                num = num * 10 + i % 10;

            distinct.Add(num);
        }

        return distinct.Count;
    }
}