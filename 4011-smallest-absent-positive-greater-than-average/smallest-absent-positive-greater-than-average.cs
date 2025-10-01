public class Solution
{
    public int SmallestAbsent(int[] nums)
    {
        var set = nums.ToHashSet();
        var avr = nums.Average();
        var res = Math.Max(1, (int)(avr + 1));

        while (set.Contains(res))
            res += 1;

        return res;
    }
}