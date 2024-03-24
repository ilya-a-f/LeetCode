public class Solution
{
    public string[] FindWords(string[] words)
    {
        var i = 0;
        var result = new string[20];

        foreach (var word in words)
        {
            var hash = Hash(word);
            if ((hash & ~rows[0]) == 0 ||
                (hash & ~rows[1]) == 0 ||
                (hash & ~rows[2]) == 0)
                result[i++] = word;
        }

        Array.Resize(ref result, i);
        return result;
    }

    static int[] rows =
    [
        Hash("qwertyuiop"), Hash("asdfghjkl"), Hash("zxcvbnm")
    ];

    public static int Hash(string s)
    {
        var hash = 0;
        foreach (var c in s)
            hash |= 1 << c;
        return hash;
    }
}