public class Solution
{
    public long RepairCars(int[] ranks, int cars)
    {
        var minTime = 0L;
        var maxTime = long.MaxValue;

        while (minTime < maxTime)
        {
            var repairedCars = 0L;
            var time = minTime + (maxTime - minTime) / 2;

            foreach (var rank in ranks)
                repairedCars += (long)Math.Sqrt(time / rank);

            if (repairedCars < cars)
                minTime = time + 1;
            else
                maxTime = time;
        }

        return minTime;
    }
}