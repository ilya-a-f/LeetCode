public class Solution
{
    public int SmallestCommonElement(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var cols = new int[m];

        foreach (var num in mat[0])
        {
            var count = 1;

            for (var r = 1; r < mat.Length; r++)
            for (var c = cols[r]; c < n; c++)
            {
                if (mat[r][c] < num)
                    continue;

                if (mat[r][c] == num)
                    count += 1;

                cols[r] = c;
                break;
            }

            if (count == m)
                return num;
        }

        return -1;
    }
}