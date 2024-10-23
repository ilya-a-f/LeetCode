public class Solution
{
    const double Epsilon = 1e-6;

    public double MinmaxGasDist(int[] stations, int k)
    {
        var left = 0d;
        var right = 0d;
        var distances = new double[stations.Length - 1];
        
        for (var i = 0; i < distances.Length; i++)
        {
            distances[i] = stations[i + 1] - stations[i];
            right = Math.Max(right, distances[i]);
        }

        while (right - left > Epsilon)
        {
            var mid = (left + right) / 2;

            if (IsPossible(mid))
                right = mid;
            else
                left = mid;
        }

        return (left + right) / 2;

        bool IsPossible(double penalty)
        {
            var count = 0;

            foreach (var distance in distances)
            {
                var n = (int)(Math.Ceiling(distance / penalty) - 1);
                if ((count += n) > k)
                    return false;
            }

            return true;
        }
    }
}