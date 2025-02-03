public class Solution
{
    public string ShiftingLetters(string s, int[] shifts)
    {
        var shift = -'a';
        var result = s.ToCharArray();
        const int size = 'z' - 'a' + 1;

        for (var i = 1; i <= s.Length; i++)
        {
            shift = (shifts[^i] + shift) % size;
            var c = (result[^i] + shift) % size;
            result[^i] = (char)(c + 'a');
        }

        return new string(result);
    }
}