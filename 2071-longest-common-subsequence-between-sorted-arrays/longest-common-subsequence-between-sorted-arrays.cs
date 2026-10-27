using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var freq = new Dictionary<int, int>();
        var result = new List<int>();

        foreach (var array in arrays)
        foreach (var number in array)
        {
            ref var count = ref GetValueRefOrAddDefault(
                freq, number, out var exists);

            if (++count == arrays.Length)
                result.Add(number);
        }

        return result;
    }
}