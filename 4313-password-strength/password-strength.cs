public class Solution
{
    const string Set = "!@#$";

    public int PasswordStrength(string password)
    {
        var lower = 0;
        var upper = 0;
        var digit = 0;
        var specs = 0;

        foreach (var c in password)
        {
            lower |= char.IsLower(c) ? 1 << c : 0;
            upper |= char.IsUpper(c) ? 1 << c : 0;
            digit |= char.IsDigit(c) ? 1 << c : 0;
            specs |= Set.Contains(c) ? 1 << c : 0;
        }

        return 1 * int.PopCount(lower)
             + 2 * int.PopCount(upper)
             + 3 * int.PopCount(digit)
             + 5 * int.PopCount(specs);
    }
}