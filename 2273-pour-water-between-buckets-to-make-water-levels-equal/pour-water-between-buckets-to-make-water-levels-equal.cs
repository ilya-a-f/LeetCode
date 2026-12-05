public class Solution
{
    const double Tolerance = 1e-5;

    public double EqualizeWater(int[] buckets, int loss)
    {
        var left = 1d * buckets.Min();
        var right = 1d * buckets.Max();
        var factor = 1d - loss / 100.0d;

        while (Math.Abs(right - left) > Tolerance)
        {
            var level = left + (right - left) / 2;

            if (IsUnreachable(level))
                right = level;
            else
                left = level;
        }

        return left;

        bool IsUnreachable(double level)
        {
            var totalSurplus = 0d;
            var totalDeficit = 0d;

            foreach (var bucket in buckets)
            {
                if (bucket > level)
                    totalSurplus += bucket - level;
                else
                    totalDeficit += level - bucket;
            }

            return totalSurplus * factor < totalDeficit;
        }
    }
}