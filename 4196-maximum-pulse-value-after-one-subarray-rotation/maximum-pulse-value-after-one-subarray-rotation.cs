public class Solution {
    public long MaxValue(int[] nums) {
        int n = nums.Length;
        long P = 0;
        long basePulse = 0;
        const long NEG_INF = long.MinValue / 4;
        long maxEvenSame = NEG_INF, maxOddSame = NEG_INF;
        long maxEvenDiff = NEG_INF, maxOddDiff = NEG_INF;
        long bestDelta = 0;

        for (int r = 0; r < n; r++) {
            int sr = (r % 2 == 0) ? 1 : -1;
            P += (long)sr * nums[r];

            if (r % 2 == 0) {
                if (maxEvenSame > NEG_INF) {
                    long cand = 2 * (maxEvenSame - P);
                    if (cand > bestDelta) bestDelta = cand;
                }
                if (maxOddDiff > NEG_INF) {
                    long cand = 2 * (maxOddDiff - P);
                    if (cand > bestDelta) bestDelta = cand;
                }
            } else {
                if (maxOddSame > NEG_INF) {
                    long cand = 2 * (maxOddSame - P);
                    if (cand > bestDelta) bestDelta = cand;
                }
                if (maxEvenDiff > NEG_INF) {
                    long cand = 2 * (maxEvenDiff - P);
                    if (cand > bestDelta) bestDelta = cand;
                }
            }

            long diffVal = P - (long)sr * nums[r];
            if (r % 2 == 0) {
                if (P > maxEvenSame) maxEvenSame = P;
                if (diffVal > maxEvenDiff) maxEvenDiff = diffVal;
            } else {
                if (P > maxOddSame) maxOddSame = P;
                if (diffVal > maxOddDiff) maxOddDiff = diffVal;
            }
        }

        basePulse = P;
        return basePulse + bestDelta;
    }
}