public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var indices = new int[arrays.Length];
        var minimum = new SortedSet<int>();
        var result = new List<int>();

        foreach (var array in arrays)
            minimum.Add(array[0]);

        var counter = 0;
        do
        {
            counter = 0;
            var min = minimum.Min;
            minimum.Remove(min);

            for (var i = 0; i < arrays.Length; i++)
            {
                if (indices[i] == arrays[i].Length)
                    continue;

                if (arrays[i][indices[i]] == min)
                {
                    counter += 1;
                    var j = indices[i] += 1;
                    if (j < arrays[i].Length)
                        minimum.Add(arrays[i][j]);
                }
            }

            if (counter == arrays.Length)
                result.Add(min);
        }
        while (counter > 0);

        return result;
    }
}