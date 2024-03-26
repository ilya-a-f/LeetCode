public class Solution
{
    public int CountAsterisks(string s) => s
        .Aggregate((bars: 0, asterisks: 0),
            (a, c) => c switch
            {
                '|' => (a.bars + 1, a.asterisks),
                '*' when int.IsEvenInteger(a.bars) => (a.bars, a.asterisks + 1),
                _ => a,
            }).asterisks;
}