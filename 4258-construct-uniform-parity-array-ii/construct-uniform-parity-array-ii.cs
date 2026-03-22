public class Solution {
    public bool UniformArray(int[] nums1) {
        int minOdd = int.MaxValue, minEven = int.MaxValue;
        int oddCount = 0, evenCount = 0;

        foreach (int x in nums1) {
            if (x % 2 == 1) { oddCount++; minOdd = Math.Min(minOdd, x); }
            else             { evenCount++; minEven = Math.Min(minEven, x); }
        }

        // All even: only if there are no odd elements
        bool allEvenPossible = oddCount == 0;

        // All odd: no even elements, OR smallest odd < smallest even
        bool allOddPossible = evenCount == 0 || (oddCount > 0 && minOdd < minEven);

        return allEvenPossible || allOddPossible;
    }
}