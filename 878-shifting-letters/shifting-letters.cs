public class Solution
{
    const int size = 'z' - 'a' + 1;

    public string ShiftingLetters(string s, int[] shifts)
    {
        var shift = 0;
        var result = s.ToCharArray();

        for (var i = shifts.Length - 1; i >= 0; i--)
        {
            shift = (shift + shifts[i]) % size;
            var c = (shift + s[i] - 'a') % size;
            result[i] = (char)(c + 'a');
        }

        return new string(result);
    }
}