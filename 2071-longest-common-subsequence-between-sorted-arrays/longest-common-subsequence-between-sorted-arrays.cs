public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        const int MaxNum = 100;
        var result = new List<int>();
        Span<int> freq = stackalloc int[MaxNum + 1];

        foreach (var array in arrays)
        foreach (var number in array)
        {
            if (++freq[number] == arrays.Length)
                result.Add(number);
        }

        return result;
    }
}