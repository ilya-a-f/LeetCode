public class Solution
{
    public int MaxEqualRowsAfterFlips(int[][] matrix)
    {
        var freq = new Dictionary<string, int>();
        var result = 0;

        foreach (var row in matrix)
        {
            var str1 = ToStr1(row);
            var str2 = ToStr2(row);

            freq.TryAdd(str1, 0);
            freq.TryAdd(str2, 0);
            freq[str1] += 1;
            freq[str2] += 1;
            result = Math.Max(result, freq[str1] + freq[str2]);

            //Console.WriteLine(str1);
            //Console.WriteLine(str2);
        }

        return result / 2;

        string ToStr1(int[] arr) => string.Concat(arr);

        string ToStr2(int[] arr) => string.Concat(arr.Select(a => 1 - a));
    }
}