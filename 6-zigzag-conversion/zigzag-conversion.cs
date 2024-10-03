public class Solution
{
    public string Convert(string s, int numRows)
    {
        if (numRows == 1)
            return s;

        var index = 0;
        var delta = -1;
        var rows = new StringBuilder[numRows];

        foreach (var c in s)
        {
            rows[index] ??= new();
            rows[index].Append(c);

            if (index == 0 || index == numRows - 1)
                delta = -delta;

            index += delta;
        }

        var result = new StringBuilder();
        foreach (var row in rows)
            result.Append(row);

        return result.ToString();
    }
}