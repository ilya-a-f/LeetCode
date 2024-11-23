public class Solution
{
    public char[][] RotateTheBox(char[][] box)
    {
        var rows = box.Length;
        var cols = box[0].Length;
        var result = Array.ConvertAll(new char[cols], _ => new char[rows]);

        // transpose
        for (var row = 0; row < rows; row++)
        for (var col = 0; col < cols; col++)
            result[col][row] = box[row][col];

        // reverse
        foreach (var row in result)
            Array.Reverse(row);
        
        // rotation
        (rows, cols) = (cols, rows);

        // gravity
        for (int col = 0; col < cols; col++)
        for (int row = 1, i = 0; row <= rows; row++)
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

                //case '.':
                //    break;
            }
        }

        return result;
    }
}