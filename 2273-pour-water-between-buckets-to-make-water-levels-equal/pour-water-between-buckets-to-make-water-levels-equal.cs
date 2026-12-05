public class Solution
{
    public double EqualizeWater(int[] buckets, int loss)
    {
        var left = 1d * buckets.Min();
        var right = 1d * buckets.Max();

        while (Math.Abs(right - left) > 0.00001d)
        {
            var mid = left + (right - left) / 2;

            if (Possible(mid))
                left = mid;
            else
                right = mid;
        }

        return left;

        bool Possible(double target)
        {
            var excess = 0d;
            var deficit = 0d;

            foreach (var bucket in buckets)
            {
                if (bucket < target)
                    deficit += target - 1d * bucket;
                else
                    excess += bucket - 1d * target;
            }

            return excess * (1 - loss / 100.0d) >= deficit;
        }
    }
}