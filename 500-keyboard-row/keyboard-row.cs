public class Solution
{
    public string[] FindWords(string[] words) =>
    (
        from word in words
        let hash = Hash(word)
        where 
            (hash & ~row1) == 0 ||
            (hash & ~row2) == 0 ||
            (hash & ~row3) == 0
        select word
    ).ToArray();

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