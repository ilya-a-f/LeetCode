public class Solution
{
    const int size = 'z' - 'a' + 1;

    public string ShiftingLetters(string s, int[] shifts)
    {
        for (var i = shifts.Length - 1; i > 0; i--)
            shifts[i - 1] += shifts[i] % size;
        
        var result = new StringBuilder();
        for (var i = 0; i < s.Length; i++)
        {
            var c = s[i] - 'a';
            c += shifts[i];
            c %= size;
            result.Append((char)(c + 'a'));
        }

        return result.ToString();
    }
}