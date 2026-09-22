public class Solution
{
    public long MaxValue(int[] nums)
    {
        var n = nums.Length;
        var pulse1 = 0L;
        var pulse2 = 0L;
        var minDiffs = new[] { long.MaxValue / 2, 0L };
        var maxGain = 0L;

        for (var i = 0; i < n; i++)
        {
            pulse1 += nums[i] * (int.IsEvenInteger(i) ? +1 : -1);
            pulse2 += nums[i] * (int.IsEvenInteger(i) ? -1 : +1);

            ref var minDiff = ref minDiffs[i & 1];
            var diff = pulse2 - pulse1;
            var gain = diff - minDiff;

            maxGain = Math.Max(gain, maxGain);
            minDiff = Math.Min(diff, minDiff);
        }

        return pulse1 + maxGain;
    }
}