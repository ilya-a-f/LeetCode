public class Solution
{
    public int[] XorQueries(int[] arr, int[][] queries)
    {
        var xor = 0;
        var pre = Array.ConvertAll(arr, a => xor ^= a);
        return Array.ConvertAll(queries, q => arr[q[0]] ^ pre[q[0]] ^ pre[q[1]]);
    }
}