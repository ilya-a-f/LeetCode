public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var set = nums.ToHashSet();
        var add = new HashSet<int>();

        foreach (var n in set)
        {
            var num = 0;
            for (var i = n; i > 0; i /= 10)
                num = num * 10 + i % 10;
            
            if (!set.Contains(num))
                add.Add(num);
        }

        return set.Count + add.Count;
    }
}