public class Solution
{
    public IList<string> CellsInRange(string s)
    {
        var result =
            from col in Enumerable.Range(s[0], s[3] - s[0] + 1)
            from row in Enumerable.Range(s[1], s[4] - s[1] + 1)
            orderby col, row
            select $"{(char)col}{(char)row}";

        return result.ToList();
    }
}