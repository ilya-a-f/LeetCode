public class Solution
{
    public char[][] RotateTheBox(char[][] box)
    {
        var m = box.Length;
        var n = box[0].Length;
        var result = Array.ConvertAll(new char[n], _ => new char[m]);

        // transpose
        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
            result[col][row] = box[row][col];
        
        // reverse
        foreach (var row in result)
            Array.Reverse(row);

        // gravity
        for (int col = 0; col < m; col++)
        for (int row = 1, i = 0; row <= n; row++)
        {
            switch (result[^row][col])
            {
                case '#':
                    result[^row][col] = '.';
                    result[^++i][col] = '#';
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