public class Spreadsheet
{
    int rows;
    Dictionary<string, int> cells = [];

    public Spreadsheet(int rows) =>
        this.rows = rows;

    public void SetCell(string cell, int value) =>
        cells[cell] = value;

    public void ResetCell(string cell) =>
        cells.Remove(cell);

    public int GetValue(string formula)
    {
        var span = formula.AsSpan();
        var plus = formula.IndexOf('+');
        var num1 = ParseIntOrGetValue(span[1..plus]);
        var num2 = ParseIntOrGetValue(span[++plus..]);
        return num1 + num2;
    }

    private int ParseIntOrGetValue(ReadOnlySpan<char> span)
    {
        var lookup = cells.GetAlternateLookup<ReadOnlySpan<char>>();

        if (int.TryParse(span, out var num))
            return num;

        if (lookup.TryGetValue(span, out num))
            return num;

        return 0;
    }
}