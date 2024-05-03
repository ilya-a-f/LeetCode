public class Solution
{
    public int MaximumUnits(int[][] boxTypes, int truckSize) =>
        boxTypes.OrderByDescending(bt => bt[1]).Sum(boxType =>
        {
            var load = Math.Min(truckSize, boxType[0]);
            truckSize -= load;
            return load * boxType[1];
        });
}