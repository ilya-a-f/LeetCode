public class Solution
{
    const double epsilon = 0.000_000_1;

    public double MinmaxGasDist(int[] stations, int k)
    {
        double left = 0d;
        double right = 1d * (stations.Max() - stations.Min()) / k;

        while (right - left > epsilon)
        {
            var mid = left + (right - left) / 2;

            if (IsPossible(mid))
                right = mid;
            else
                left = mid;
        }

        return left;

        bool IsPossible(double penalty)
        {
            var count = 0;
            var prev = stations[0];

            foreach (var station in stations)
            {
                var distance = station - prev;
                var n = distance / penalty;
                count += (int)n;
                prev = station;

                if (count > k)
                    return false;
            }

            return true;
        }
    }
}