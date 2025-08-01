public class Solution
{
    public IList<IList<int>> Generate(int numRows)
    {
        var rows = new List<IList<int>>();
        var prevRow = new int[0];
        for (var i = 1; i <= numRows; i++)
        {
            var row = new int[i];
            row[0] = row[^1] = 1;
            
            for (var j = 1; j < i - 1; j++)
            {
                row[j] = prevRow[j-1] + prevRow[j];
            }

            rows.Add(row);
            prevRow = row;
        }

        return rows;
    }
}