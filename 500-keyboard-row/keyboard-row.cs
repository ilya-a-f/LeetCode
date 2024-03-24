public class Solution
{
    public string[] FindWords(string[] words)
    {
        var i = 0;
        var result = new string[words.Length];

        foreach (var word in words)
        {
            var hash = Hash(word);
            if ((hash & ~row1) == 0 ||
                (hash & ~row2) == 0 ||
                (hash & ~row3) == 0)
                result[i++] = word;
        }

        Array.Resize(ref result, i);
        return result;
    }

    static int row1 = Hash("qwertyuiop");
    static int row2 = Hash("asdfghjkl");
    static int row3 = Hash("zxcvbnm");

    public static int Hash(string s)
    {
        var hash = 0;
        foreach (var c in s)
            hash |= 1 << c;
        return hash;
    }
}