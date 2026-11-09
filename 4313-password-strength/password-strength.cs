public class Solution
{
    public int PasswordStrength(string password)
    {
        var result = 0;
        var set = "!@#$".ToHashSet();
        var distinct = new HashSet<char>();

        foreach (var c in password)
        {
            if (!distinct.Add(c))
                continue;

            result += c switch
            {
                _ when char.IsLower(c) => 1,
                _ when char.IsUpper(c) => 2,
                _ when char.IsDigit(c) => 3,
                _ when set.Contains(c) => 5,
                _                      => 0,
            };
        }

        return result;
    }
}