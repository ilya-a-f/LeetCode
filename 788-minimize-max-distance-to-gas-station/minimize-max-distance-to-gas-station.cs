public class Solution
{
    const double Epsilon = 1e-6;

    public double MinmaxGasDist(int[] stations, int k)
    {
        var left = 0d;
        var right = 0d;
        
        for (var i = 1; i < stations.Length; i++)
            right = Math.Max(right, stations[i] - stations[i - 1]);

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