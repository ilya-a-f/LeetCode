public class Solution
{
    public int KItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k)
    {
        if (k <= numOnes + numZeros)
            return Math.Min(k, numOnes);
        else
            return numOnes - (k - numOnes - numZeros);                   
    }
}