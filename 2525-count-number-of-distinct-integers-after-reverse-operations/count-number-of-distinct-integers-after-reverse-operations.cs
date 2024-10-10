public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var set = nums.ToHashSet();

        foreach (var n in set.ToList())
        {
            var num = 0;
            for (var i = n; i > 0; i /= 10)
                num = num * 10 + i % 10;
            
            set.Add(num);
        }

        return set.Count;
    }
}