public class Solution
{
    public int SmallestCommonElement(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var cols = new int[m];

        foreach (var num in mat[0])
        {
            var count = 0;

            for (var row = 0; row < m; row++)
            for (; cols[row] < n; cols[row]++)
            {
                var col = cols[row];

                if (mat[row][col] < num)
                    continue;

                if (mat[row][col] == num)
                    count += 1;

                break;
            }

            if (count == m)
                return num;
        }

        return -1;
    }
}