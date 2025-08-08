public class Solution
{
    public int SmallestCommonElement(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var cols = new int[m];

        foreach (var num in mat[0])
        {
            var found = 0;

            for (var row = 0; row < m; row++)
            for (; cols[row] < n; cols[row]++)
            {
                var col = cols[row];

                if (mat[row][col] == num)
                    found += 1;

                if (mat[row][col] >= num)
                    break;
            }

            if (found == m)
                return num;
        }

        return -1;
    }
}