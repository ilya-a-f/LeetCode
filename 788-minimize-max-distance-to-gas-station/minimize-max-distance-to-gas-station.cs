public class Solution
{
    const double Epsilon = 1e-6;

    public double MinmaxGasDist(int[] stations, int k)
    {
        var gaps = stations.Skip(1).Zip(stations, (a, b) => 1d * a - b).ToList();

        var left = 0d;
        var right = gaps.Max();

        while (right - left > Epsilon)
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

            foreach (var gap in gaps)
            {
                count += (int)(gap / penalty);

                if (count > k)
                    return false;
            }

            return true;
        }
    }
}