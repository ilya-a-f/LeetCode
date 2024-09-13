public class Solution
{
    public int[] XorQueries(int[] arr, int[][] queries)
    {
        var acc = 0;
        var xor = arr.Select(a => acc ^= a).ToList();
        return [..queries.Select(q => arr[q[0]] ^ xor[q[0]] ^ xor[q[1]])];
    }
}