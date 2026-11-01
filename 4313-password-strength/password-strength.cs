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

        return int.PopCount(lower) * 1
             + int.PopCount(upper) * 2
             + int.PopCount(digit) * 3
             + int.PopCount(specs) * 5;
    }
}