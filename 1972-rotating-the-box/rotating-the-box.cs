public class Solution
{
    public char[][] RotateTheBox(char[][] box)
    {
        var rows = box.Length;
        var cols = box[0].Length;
        var result = Array.ConvertAll(new char[cols], _ => new char[rows]);

        // rotation
        for (var row = 0; row < rows; row++)
        for (var col = 0; col < cols; col++)
        {
            result[col][rows - row - 1] = box[row][col];
        }

        (rows, cols) = (cols, rows);

        // gravity
        for (int col = 0; col < cols; col++)
        for (int row = 1, p = 0; row <= rows; row++)
        {
            switch (result[^row][col])
            {
                case '#':
                    result[^row][col] = '.';
                    result[^++p][col] = '#';
                    break;

                case '*':
                    p = row;
                    break;

                case '.':
                    break;
            }
        }

        return result;
    }
}