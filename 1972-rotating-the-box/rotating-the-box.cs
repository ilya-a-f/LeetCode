public class Solution
{
    public char[][] RotateTheBox(char[][] box)
    {
        var m = box.Length;
        var n = box[0].Length;
        var result = Array.ConvertAll(new char[n], _ => new char[m]);

        // rotation
        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
            result[col][m - row - 1] = box[row][col];

        // gravity
        for (var col = 0; col < m; col++)
        for (int row = n - 1, i = n; row >= 0; row--)
        {
            switch (result[row][col])
            {
                case '#':
                    result[row][col] = '.';
                    result[--i][col] = '#';
                    break;

                case '*':
                    i = row;
                    break;

                case '.':
                    break;
            }
        }

        return result;
    }
}