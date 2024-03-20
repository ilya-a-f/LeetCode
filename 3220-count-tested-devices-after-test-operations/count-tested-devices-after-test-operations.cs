public class Solution
{
    public int CountTestedDevices(int[] batteryPercentages) =>
        batteryPercentages.Aggregate(0, (r, b) => r += b > r ? 1 : 0);
}