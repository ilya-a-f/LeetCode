public class Solution
{
    public string GreatestLetter(string s)
    {
        var upper = 0;
        var lower = 0;

        foreach (var c in s)
        {
            if (char.IsUpper(c))
                upper |= 1 << c;
            else
                lower |= 1 << c;
        }

        var r = int.Log2(upper & lower);
        return r != 0 ? $"{(char)(r + 'A' - 1)}" : "";
    }
}