public class Solution
{
    public int FirstUniqueFreq(int[] nums)
    {
        var freq1 = nums.CountBy(num => num).ToDictionary();
        var freq2 = freq1.CountBy(kv => kv.Value).ToDictionary();

        foreach (var num in nums)
        {
            var f = freq1[num];

            if (freq2[f] == 1)
                return num;
        }

        return -1;
    }
}