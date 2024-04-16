public class Solution
{
    public long RepairCars(int[] ranks, int cars)
    {
        var minTime = 0L;
        var maxTime = 1L * ranks.Max() * cars * cars;

        while (minTime < maxTime)
        {
            var time = minTime + (maxTime - minTime) / 2;

            var repairedCars = 0L;
            foreach (var rank in ranks)
                repairedCars += (int)Math.Sqrt(time / rank);

            if (repairedCars >= cars)
                maxTime = time;
            else
                minTime = time + 1;
        }

        return minTime;
    }
}