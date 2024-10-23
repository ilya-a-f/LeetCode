public class Solution
{
    const double Epsilon = 1e-6;

    public double MinmaxGasDist(int[] stations, int k)
    {
        var left = 0d;
        var right = 0d;
        var gaps = new double[stations.Length - 1];
        
        for (var i = 0; i < gaps.Length; i++)
        {
            gaps[i] = stations[i + 1] - stations[i];
            right = Math.Max(right, gaps[i]);
        }

        Array.Sort(gaps);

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
                var n = (int)(gap / penalty);
                if ((count += n) > k)
                    return false;
            }

            return true;
        }
    }
}