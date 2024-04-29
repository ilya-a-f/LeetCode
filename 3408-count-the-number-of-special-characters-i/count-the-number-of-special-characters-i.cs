public class Solution
{
    public int NumberOfSpecialChars(string word)
    {
        var lower = 0;
        var upper = 0;

        foreach (var c in word)
        {
            lower |= char.IsLower(c) ? 1 << c : 0;
            upper |= char.IsUpper(c) ? 1 << c : 0;
        }

        return int.PopCount(lower & upper);
    }
}