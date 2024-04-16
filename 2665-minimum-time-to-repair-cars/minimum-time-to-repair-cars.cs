public class Solution
{
    public long RepairCars(int[] ranks, int cars)
    {
        var minTime = 0L;
        var maxTime = long.MaxValue;

        while (minTime < maxTime)
        {
            var time = minTime + (maxTime - minTime) / 2;
            var repairedCars = ranks.Sum(rank => (long)Math.Sqrt(time / rank));
            if (repairedCars >= cars)
            {
                maxTime = time;
            }
            else
            {
                minTime = time + 1;
            }            
        }    

        return minTime;
    }
}