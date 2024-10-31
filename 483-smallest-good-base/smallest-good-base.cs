public class Solution {
    public string SmallestGoodBase(string n) {
        long low = long.Parse(n);
        int high = (int) (Math.Log(low + 1) / Math.Log(2)) - 1;
        
        long result = low - 1;
        for (int m = high; m > 1; m--) {
            long k = (long) Math.Pow(low, 1.0 / m);
            if (Geometric(k, m) == low) {
                return k.ToString();
            }
        }
        return result.ToString();
    }

    private long Geometric(long b, int m) {
        long result = 0;
        for (int i = 0; i <= m; i++) {
            result = 1 + result * b;
        }
        return result;
    }
}