public class Solution
{
    public int KItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k) =>
        (k <= numOnes + numZeros) ? Math.Min(k, numOnes) : (numOnes - (k - numOnes - numZeros));
}