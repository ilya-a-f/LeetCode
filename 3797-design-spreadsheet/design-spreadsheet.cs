public class Spreadsheet
{
    int rows;
    Dictionary<string, int> cells = [];

    public Spreadsheet(int rows) => this.rows = rows;
    
    public void SetCell(string cell, int value)
    {
        cells[cell] = value;
    }

    public void ResetCell(string cell)
    {
        cells.Remove(cell);
    }

    public int GetValue(string formula)
    {
        var plus = formula.IndexOf('+');
        var op1 = formula.AsSpan(1..plus);
        var op2 = formula.AsSpan(++plus..);
        var lookup = cells.GetAlternateLookup<ReadOnlySpan<char>>();

        if (!int.TryParse(op1, out var num1))
            lookup.TryGetValue(op1, out num1);

        if (!int.TryParse(op2, out var num2))
            lookup.TryGetValue(op2, out num2);

        return num1 + num2;
    }
}