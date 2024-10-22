public class Solution
{
    const double epsilon = 0.000_001;

    public double MinmaxGasDist(int[] stations, int k)
    {
        var left = 0d;
        var right = (stations.Max() - stations.Min()) / (double)k;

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
                count += (int)((station - prev) / penalty);
                prev = station;
                if (count > k)
                    return false;
            }

            return true;
        }
    }
}