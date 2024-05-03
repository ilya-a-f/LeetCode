public class Solution
{
    public int MaximumUnits(int[][] boxTypes, int truckSize)
    {
        var result = 0;

        return boxTypes.OrderByDescending(bt => bt[1])
            .Sum(boxType =>
        {
            var boxes = boxType[0];
            var units = boxType[1];

            var load = Math.Min(truckSize, boxes);
            truckSize -= load;
            return load * units;
        });
    }
}