public class Solution
{
    public string Convert(string s, int numRows)
    {
        if (numRows == 1)
            return s;

        var index = 0;
        var delta = -1;
        var rows = new List<char>[numRows];

        foreach (var c in s)
        {
            rows[index] ??= new();
            rows[index].Add(c);

            if (index == 0 || index == numRows - 1)
                delta = -delta;

            index += delta;
        }

        var result = new StringBuilder();

        foreach (var row in rows)
            if (row != null)
                result.AppendJoin(string.Empty, row);

        return result.ToString();
    }
}