public class Solution
{
    public int NumberOfSpecialChars(string word)
    {
        var lower = 0;
        var upper = 0;

        foreach (var ch in word)
        {
            lower |= char.IsLower(ch) ? 1 << ch : 0;
            upper |= char.IsUpper(ch) ? 1 << ch : 0;
        }

        return int.PopCount(lower & upper);
    }
}