public class Solution
{
    public int[] XorQueries(int[] arr, int[][] queries)
    {
        var xor = 0;
        var prefix = Array.ConvertAll(arr, a => xor ^= a);
        //Console.WriteLine(string.Join(", ", prefix));
        var result = Array.ConvertAll(queries, q => prefix[q[0]] ^ prefix[q[1]] ^ arr[q[0]]);
        return result;        
    }
}