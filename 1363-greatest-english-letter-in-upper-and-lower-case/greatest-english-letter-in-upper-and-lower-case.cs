public class Solution
{
    public string GreatestLetter(string s)
    {
        var upper = 0;
        var lower = 0;

        foreach (var c in s)
        {
            upper |= char.IsUpper(c) ? 1 << c : 0;
            lower |= char.IsLower(c) ? 1 << c : 0;
        }

        var r = int.Log2(upper & lower);
        return new string((char)('A' + r - 1), Math.Sign(r));
    }
}