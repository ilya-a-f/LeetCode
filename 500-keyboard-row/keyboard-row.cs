public class Solution
{
    HashSet<char>[] rows = [new("qwertyuiop"), new("asdfghjkl"), new("zxcvbnm")];

    public string[] FindWords(string[] words) =>
    (
        from word in words
        let hs = word.ToLower().ToHashSet()
        where rows.Any(row => hs.IsSubsetOf(row))
        select word
    ).ToArray();
}