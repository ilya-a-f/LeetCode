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

            if (IsLevelUnreachable(level))
                right = level;
            else
                left = level;
        }

        return left;

        bool IsLevelUnreachable(double level)
        {
            var totalExcess = 0d;
            var totalDeficit = 0d;

            foreach (var bucket in buckets)
            {
                if (bucket > level)
                    totalExcess += bucket - level;
                else
                    totalDeficit += level - bucket;
            }

            return totalExcess * factor < totalDeficit;
        }
    }
}