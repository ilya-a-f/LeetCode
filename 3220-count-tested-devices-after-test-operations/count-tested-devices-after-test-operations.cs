public class Solution
{
    public int CountTestedDevices(int[] batteryPercentages) =>
        batteryPercentages.Aggregate(0, (a, b) => a + (b > a ? 1 : 0));
}