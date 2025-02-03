public class Solution
{
    const int alphabet = 'z' - 'a' + 1;

    public string ShiftingLetters(string s, int[] shifts)
    {
        var shift = -'a';
        var result = s.ToCharArray();

        for (var i = 1; i <= s.Length; i++)
        {
            shift = (shift + shifts[^i]) % alphabet;
            var c = (shift + result[^i]) % alphabet;
            result[^i] = (char)(c + 'a');
        }

        return new string(result);
    }
}