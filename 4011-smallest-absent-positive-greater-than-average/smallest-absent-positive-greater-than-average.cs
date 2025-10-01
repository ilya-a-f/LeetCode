public class Solution
{
    public int SmallestAbsent(int[] nums)
    {
        var avr = nums.Average();
        var res = (int)Math.Floor(avr) + 1;
        res = Math.Max(1, res);

        var set = nums.ToHashSet();
        while (set.Contains(res))
            res += 1;

        return res;
    }
}