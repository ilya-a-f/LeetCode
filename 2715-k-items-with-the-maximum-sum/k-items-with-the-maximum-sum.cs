public class Solution
{
    public int KItemsWithMaximumSum(int numOnes, int numZeros, int numNegOnes, int k)
    {
        return Enumerable.Repeat(1, numOnes)
        .Concat(Enumerable.Repeat(0, numZeros))
        .Concat(Enumerable.Repeat(-1, numNegOnes))
        .Take(k).Sum();
    }
}