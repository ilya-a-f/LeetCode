public class Solution
{
    public int[] XorQueries(int[] arr, int[][] queries)
    {
        var acc = 0;
        var xor = Array.ConvertAll(arr, a => acc ^= a);
        return Array.ConvertAll(queries, q => arr[q[0]] ^ xor[q[0]] ^ xor[q[1]]);
    }
}