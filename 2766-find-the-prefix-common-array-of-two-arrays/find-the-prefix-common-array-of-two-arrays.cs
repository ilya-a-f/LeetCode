public class Solution
{
    public int[] FindThePrefixCommonArray(int[] A, int[] B)
    {
        var n = A.Length;
        var result = new int[n];
        long numsA = 0, numsB = 0;

        for (var i = 0; i < n; i++)
        {
            numsA |= 1L << A[i];
            numsB |= 1L << B[i];
            result[i] = (int)long.PopCount(numsA & numsB);
        }

        return result;
    }
}