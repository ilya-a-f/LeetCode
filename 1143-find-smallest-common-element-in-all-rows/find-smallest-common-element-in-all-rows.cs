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

            for (var row = 1; row < mat.Length; row++)
            for (; cols[row] < n; cols[row]++)
            {
                if (mat[row][cols[row]] < num)
                    continue;

                if (mat[row][cols[row]] == num)
                    count += 1;

                break;
            }

            if (count == m)
                return num;
        }

        return -1;
    }
}