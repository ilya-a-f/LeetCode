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
            var prev = (double)stations[0];
            var index = 1;

            while (index < stations.Length)
            {
                if (prev + penalty >= stations[index])
                {
                    prev = stations[index++];
                }
                else
                {
                    prev += penalty;
                    if (++count > k)
                        return false;
                }
            }

            return true;
        }
    }
}