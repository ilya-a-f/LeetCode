public class Solution
{
    public int CountTestedDevices(int[] batteryPercentages) =>
        batteryPercentages.Aggregate(0, (acc, bp) =>
            (bp - acc) > 0 ? acc + 1 : acc);
}