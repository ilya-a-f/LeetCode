public class Solution
{
    public long RepairCars(int[] ranks, int cars)
    {
        var left = 0L;
        var right = long.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (RepairedCars(mid) >= cars)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }            
        }    

        return left;    


        long RepairedCars(long time) => ranks.Sum(rank => (long)Math.Sqrt(time / rank));
    }
}