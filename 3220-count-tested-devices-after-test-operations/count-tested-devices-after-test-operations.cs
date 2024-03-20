public class Solution
{
    public int CountTestedDevices(int[] batteryPercentages) =>
        batteryPercentages.Aggregate(0, (res, bp) => res += bp > res ? 1 : 0);
}