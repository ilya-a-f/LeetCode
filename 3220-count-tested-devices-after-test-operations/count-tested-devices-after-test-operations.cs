public class Solution
{
    public int CountTestedDevices(int[] batteryPercentages) =>
        batteryPercentages.Aggregate(0, (a, p) => a + (p > a ? 1 : 0));
}