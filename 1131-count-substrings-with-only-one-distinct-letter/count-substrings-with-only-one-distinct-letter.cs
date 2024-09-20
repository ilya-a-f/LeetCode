public class Solution
{
    public int CountLetters(string s)
    {
        var result = 0;
        var letters = 0;

        for (var i = 0; i < s.Length; i++, letters = 0)
        for (var j = i; j < s.Length; j++)
        {
            letters |= 1 << s[j];

            if (int.PopCount(letters) == 1)
                result += 1;
            else
                break;
        }

        return result;
    }
}