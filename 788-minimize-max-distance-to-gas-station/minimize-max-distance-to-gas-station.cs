public class Solution {
    public double MinmaxGasDist(int[] stations, int k) {
        double low = 0;
        double high = 1e8;

        while(high - low > 1e-6) {
            var mid = (high + low) / 2.0;

            if(PossibleWithDistance(stations, k, mid)) {
                high = mid;
            } else {
                low = mid;
            }
        }

        return low;
    }

    private bool PossibleWithDistance(int[] stations, int k, double distance) 
    {
        int used = 0;
        for(int i = 0; i < stations.Length - 1; i++) {
            used += (int)((stations[i + 1] - stations[i]) / distance);
        }

        return used <= k;
    }
}