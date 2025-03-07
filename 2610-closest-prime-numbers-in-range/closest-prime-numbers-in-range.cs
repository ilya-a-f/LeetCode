using System;
using System.Collections.Generic;

public class Solution {
    // Function to check if a number is prime
    private bool IsPrime(int num) {
        if (num < 2) return false;
        for (int d = 2; d <= Math.Sqrt(num); d++) {
            if (num % d == 0) return false;
        }
        return true;
    }

    public int[] ClosestPrimes(int left, int right) {
        int mn_diff = int.MaxValue;
        int past_prime = -1;
        int[] pair = {-1, -1};

        // Iterate over the range [max(2, left), right]
        for (int x = Math.Max(2, left); x <= right; x++) {
            if (IsPrime(x)) {  // Check if the number is prime
                if (past_prime != -1) { // Ensure we have a previous prime
                    int diff = x - past_prime;
                    if (diff < mn_diff) {
                        mn_diff = diff;
                        pair[0] = past_prime;
                        pair[1] = x;
                    }
                }
                past_prime = x;  // Update last encountered prime
                
                // If we found the minimum possible gap, return immediately
                if (mn_diff <= 2) return pair;
            }
        }
        return pair;
    }
}