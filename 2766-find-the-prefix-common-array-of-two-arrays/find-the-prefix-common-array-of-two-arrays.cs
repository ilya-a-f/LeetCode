public class Solution
{
    public int[] FindThePrefixCommonArray(int[] A, int[] B)
    {
        var n = A.Length;
        var res = new int[n];
        var nums = new HashSet<int>(n);

        for (var i = 0; i < n; i++)
        {
            res[i] = i == 0 ? 0 : res[i - 1];
            res[i] += nums.Add(A[i]) ? 0 : 1;
            res[i] += nums.Add(B[i]) ? 0 : 1;
        }

        return res;
    }
}