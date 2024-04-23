public class Solution
{
    const string special = "!@#$%^&*()-+";

    public bool StrongPasswordCheckerII(string password) =>
        password.Length >= 8 &&
        password.Any(char.IsLower) &&
        password.Any(char.IsUpper) &&
        password.Any(char.IsDigit) &&
        password.Any(special.Contains) &&
        password.Skip(1).Zip(password).All(p => p.First != p.Second);
}