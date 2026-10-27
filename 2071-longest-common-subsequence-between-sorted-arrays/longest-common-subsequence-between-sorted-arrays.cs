public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var max = int.MinValue;
        foreach (var array in arrays)
            max = Math.Max(max, array[^1]);

        var result = new List<int>();
        Span<int> freq = stackalloc int[max + 1];

        foreach (var array in arrays)
        foreach (var number in array)
        {
            if (++freq[number] == arrays.Length)
                result.Add(number);
        }

        return result;
    }
}