public class Solution
{
    public long MaxValue(int[] nums)
    {
        var minDiffs = new[] { long.MaxValue / 2, 0L };
        long pulseDir = 0L, pulseInv = 0L, maxGain = 0L;

        for (var i = 0; i < nums.Length; i++)
        {
            pulseDir += i % 2 == 0 ? +nums[i] : -nums[i];
            pulseInv += i % 2 == 0 ? -nums[i] : +nums[i];

            ref var minDiff = ref minDiffs[i & 1];
            var diff = pulseInv - pulseDir;
            var gain = diff - minDiff;

            maxGain = Math.Max(gain, maxGain);
            minDiff = Math.Min(diff, minDiff);
        }

        return pulseDir + maxGain;
    }
}