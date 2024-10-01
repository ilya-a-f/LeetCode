public class Solution
{
    static readonly int alphabet = 'z' - 'a' + 1;

    public string ShiftingLetters(string s, int[] shifts)
    {
        var shift = 0;
        var result = s.ToCharArray();

        for (var i = s.Length - 1; i >= 0; i--)
        {
            shift = (shift + shifts[i]) % alphabet;
            var c = (shift + s[i] - 'a') % alphabet;
            result[i] = (char)(c + 'a');
        }

        return new string(result);
    }
}