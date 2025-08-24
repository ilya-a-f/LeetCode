public class Solution
{
    public int[] FindThePrefixCommonArray(int[] A, int[] B)
    {
        var n = A.Length;
        var result = new int[n];
        var nums = new HashSet<int>();

        for (var i = 0; i < n; i++)
        {
            result[i] += nums.Add(A[i]) ? 0 : 1;
            result[i] += nums.Add(B[i]) ? 0 : 1;
            result[i] += result.ElementAtOrDefault(i - 1);
        }

        return result;
    }
}