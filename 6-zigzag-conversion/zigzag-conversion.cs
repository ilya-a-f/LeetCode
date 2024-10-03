public class Solution
{
    public string Convert(string s, int numRows)
    {
        var index = 0;
        var direction = numRows == 1 ? 0 : -1;
        var rows = new List<char>[numRows];

        for (var i = 0; i < numRows; i++)
            rows[i] = new();

        foreach (var c in s)
        {
            rows[index].Add(c);

            if (index == 0 || index == numRows - 1)
                direction = -direction;

            index += direction;
        }

        var result = new StringBuilder();

        foreach (var row in rows)
        foreach (var c in row)
            result.Append(c);

        return result.ToString();
    }
}