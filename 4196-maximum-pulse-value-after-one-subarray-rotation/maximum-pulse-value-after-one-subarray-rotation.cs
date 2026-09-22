public class Solution
{
    public long MaxValue(int[] nums)
    {
        long maxGain = 0L;
        long pulseDir = 0L, pulseInv = 0L;
        Span<long> minDiffs = stackalloc[] { int.MaxValue, 0L };

        for (var i = 0; i < nums.Length; i++)
        {
            pulseDir += (i & 1) == 0 ? +nums[i] : -nums[i];
            pulseInv += (i & 1) == 0 ? -nums[i] : +nums[i];

            ref var minDiff = ref minDiffs[i & 1];
            var diff = pulseInv - pulseDir;
            var gain = diff - minDiff;

            minDiff = Math.Min(diff, minDiff);
            maxGain = Math.Max(gain, maxGain);
        }

        return pulseDir + maxGain;
    }
}