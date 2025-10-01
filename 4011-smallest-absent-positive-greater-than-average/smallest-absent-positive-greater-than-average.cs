public class Solution
{
    public int SmallestAbsent(int[] nums)
    {
        var avr = (int)nums.Average();
        var res = Math.Max(1, avr + 1);

        var set = nums.ToHashSet();
        while (set.Contains(res))
            res += 1;

        return res;
    }
}