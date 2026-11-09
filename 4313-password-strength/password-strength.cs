public class Solution
{
    static HashSet<char> set = "!@#$".ToHashSet();

    static Dictionary<Predicate<char>, int> rules = new()
    {
        [char.IsLower] = 1,
        [char.IsUpper] = 2,
        [char.IsDigit] = 3,
        [set.Contains] = 5,
    };

    public int PasswordStrength(string password)
    {
        var strength = 0;

        foreach (var c in password.Distinct())
        foreach (var (rule, points) in rules)
            strength += rule(c) ? points : 0;

        return strength;
    }
}