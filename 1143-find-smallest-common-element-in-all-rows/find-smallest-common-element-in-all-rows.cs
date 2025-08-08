public class Solution
{
    public int SmallestCommonElement(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var indexes = new int[m];

        foreach (var num in mat[0])
        {
            var count = 1;

            for (var r = 1; r < mat.Length; r++)
            {
                for (; indexes[r] < n; indexes[r]++)
                {
                    var c = indexes[r];

                    if (mat[r][c] < num)
                        continue;

                    if (mat[r][c] == num)
                        count += 1;

                    break;
                }
            }

            if (count == mat.Length)
                return num;
        }

        return -1;
    }
}